using System.Net.Http;
using System.Threading.Tasks;
using TreasuryApp.Core.DTOs;
using System.Collections.Generic;
using Newtonsoft.Json;
using System.Text;
using System.IO;

namespace TreasuryApp.Client.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<BankAccountDto>> GetBankAccountsAsync()
        {
            var response = await _httpClient.GetStringAsync("/api/bankaccounts");
            return JsonConvert.DeserializeObject<List<BankAccountDto>>(response);
        }

        public async Task<List<BalanceItemDto>> GetDashboardBalancesAsync()
        {
            var response = await _httpClient.GetStringAsync("/api/dashboard/balances");
            return JsonConvert.DeserializeObject<List<BalanceItemDto>>(response);
        }

        public async Task<List<CashflowItemDto>> GetDashboardCashflowAsync()
        {
            var response = await _httpClient.GetStringAsync("/api/dashboard/cashflow");
            return JsonConvert.DeserializeObject<List<CashflowItemDto>>(response);
        }

        public async Task<List<CurrencyDto>> GetCurrenciesAsync()
        {
            var response = await _httpClient.GetStringAsync("/api/currencies");
            return JsonConvert.DeserializeObject<List<CurrencyDto>>(response);
        }

        public async Task<List<CounterpartyDto>> GetCounterpartiesAsync()
        {
            var response = await _httpClient.GetStringAsync("/api/counterparties");
            return JsonConvert.DeserializeObject<List<CounterpartyDto>>(response);
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var response = await _httpClient.GetStringAsync("/api/dashboard");
            return JsonConvert.DeserializeObject<DashboardDto>(response);
        }

        public async Task<bool> CreateBankAccountAsync(CreateBankAccountDto dto)
        {
            var content = new StringContent(JsonConvert.SerializeObject(dto), System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/bankaccounts", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> CreateSafeAsync(CreateSafeDto dto)
        {
            var content = new StringContent(JsonConvert.SerializeObject(dto), System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/safes", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<LoginResponse> LoginAsync(string username, string password)
        {
            var payload = new { Username = username, Password = password };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/auth/login", content);
            if (!response.IsSuccessStatusCode)
                return null;
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<LoginResponse>(json);
        }

        public async Task<List<ApprovalItem>> GetPendingApprovalsAsync()
        {
            var response = await _httpClient.GetStringAsync("/api/approvals/pending");
            return JsonConvert.DeserializeObject<List<ApprovalItem>>(response);
        }

        public async Task<byte[]> ExportTransactionsAsync(string url)
        {
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return null;
            return await response.Content.ReadAsByteArrayAsync();
        }

        public async Task<ImportPreviewDto> ImportTransactionsAsync(string filePath, string fileName)
        {
            using var form = new MultipartFormDataContent();
            using var fileStream = File.OpenRead(filePath);
            var fileContent = new StreamContent(fileStream);
            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
            form.Add(fileContent, "file", fileName);
            var resp = await _httpClient.PostAsync("/api/imports/transactions", form);
            if (!resp.IsSuccessStatusCode)
                return null;
            var preview = JsonConvert.DeserializeObject<ImportPreviewDto>(await resp.Content.ReadAsStringAsync());
            return preview;
        }

        public async Task<bool> CreateTransactionAsync(CreateTransactionDto dto)
        {
            var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/transactions", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<AttachmentDto?> UploadAttachmentAsync(AttachmentDto dto)
        {
            var content = new StringContent(JsonConvert.SerializeObject(dto), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("/api/attachments/upload", content);
            if (!response.IsSuccessStatusCode)
                return null;
            var responseContent = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<AttachmentDto>(responseContent);
        }

        public async Task<bool> ApproveAsync(int id, string comment)
        {
            var payload = new { Comment = comment };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"/api/approval/{id}/approve", content);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> RejectAsync(int id, string comment)
        {
            var payload = new { Comment = comment };
            var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"/api/approval/{id}/reject", content);
            return response.IsSuccessStatusCode;
        }

        // Add other API methods as needed
    }
}
