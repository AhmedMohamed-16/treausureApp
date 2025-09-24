using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TreasuryApp.Client.Services;
using TreasuryApp.Core.DTOs;
using TreasuryApp.Core.Models;
using System.Linq;

namespace TreasuryApp.Client.ViewModels
{
    public partial class TransactionFormViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        [ObservableProperty] private DateTime date = DateTime.Today;
        [ObservableProperty] private string type;
        [ObservableProperty] private decimal amount;
        [ObservableProperty] private string currency;
        [ObservableProperty] private string fromAccount;
        [ObservableProperty] private string toAccount;
        [ObservableProperty] private string counterparty;
        [ObservableProperty] private string description;
        [ObservableProperty] private ObservableCollection<string> transactionTypes = new() { "Receipt", "Payment", "Transfer" };
        [ObservableProperty] private ObservableCollection<string> currencies = new();
        [ObservableProperty] private ObservableCollection<string> accounts = new();
        [ObservableProperty] private ObservableCollection<string> counterparties = new();
        [ObservableProperty] private ObservableCollection<AttachmentDto> attachments = new();
        [ObservableProperty] private string resultMessage;
        [ObservableProperty] private string errorMessage;

        public bool IsTransfer => Type == "Transfer";
        public bool CanSubmit => Amount > 0 && !string.IsNullOrWhiteSpace(Type) && !string.IsNullOrWhiteSpace(Currency);

        public TransactionFormViewModel(ApiService apiService)
        {
            _apiService = apiService;
            LoadLookups();
        }

        private async void LoadLookups()
        {
            currencies.Clear();
            accounts.Clear();
            counterparties.Clear();

            var curList = await _apiService.GetCurrenciesAsync();
            foreach (var c in curList.Select(x => x.Code)) currencies.Add(c);

            var accList = await _apiService.GetBankAccountsAsync();
            foreach (var a in accList.Select(x => x.AccountNumber)) accounts.Add(a);

            var cpList = await _apiService.GetCounterpartiesAsync();
            foreach (var cp in cpList.Select(x => x.Name)) counterparties.Add(cp);
        }

        [RelayCommand]
        public async Task PickAttachment()
        {
            var dlg = new OpenFileDialog
            {
                AllowMultiple = true,
                Filters = { new FileDialogFilter { Name = "Files", Extensions = { "pdf", "jpg", "jpeg", "png" } } }
            };
            var files = await dlg.ShowAsync(new Window());
            if (files != null)
            {
                foreach (var file in files)
                    await UploadAttachment(file);
            }
        }

        public async void AttachmentDrop(object sender, DragEventArgs e)
        {
            if (e.Data.Contains(DataFormats.FileNames))
            {
                var files = e.Data.GetFileNames();
                foreach (var file in files)
                    await UploadAttachment(file);
            }
        }

        private async Task UploadAttachment(string filePath)
        {
            try
            {
                var fileName = Path.GetFileName(filePath);
                var dto = new AttachmentDto { FileName = fileName, Url = filePath };
                var uploadedDto = await _apiService.UploadAttachmentAsync(dto);
                if (uploadedDto != null)
                {
                    Attachments.Add(uploadedDto);
                }
                else
                {
                    ErrorMessage = "Attachment upload failed.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "Attachment error: " + ex.Message;
            }
        }

        [RelayCommand]
        public async Task Submit()
        {
            ErrorMessage = string.Empty;
            ResultMessage = string.Empty;
            try
            {
                // Map string selections to IDs using lookup lists
                var currencyObj = (await _apiService.GetCurrenciesAsync()).FirstOrDefault(x => x.Code == Currency);
                var counterpartyObj = (await _apiService.GetCounterpartiesAsync()).FirstOrDefault(x => x.Name == Counterparty);
                var accountObj = (await _apiService.GetBankAccountsAsync()).FirstOrDefault(x => x.AccountNumber == FromAccount);
                var transactionType = Enum.TryParse<TransactionType>(Type, out var tType) ? tType : TransactionType.Receipt;

                var dto = new CreateTransactionDto
                {
                    Amount = Amount,
                    Type = transactionType,
                    CounterpartyId = counterpartyObj?.Id ?? 0,
                    CurrencyId = currencyObj?.Id ?? 0,
                    BankAccountId = accountObj?.BankAccountId,
                    Date = Date,
                    CreatedBy = "CurrentUser", // Replace with actual user context
                    Description = Description
                };
                bool result = await _apiService.CreateTransactionAsync(dto);
                ResultMessage = result ? "Transaction created successfully." : "Transaction creation failed.";
            }
            catch (Exception ex)
            {
                ErrorMessage = "Error: " + ex.Message;
            }
        }
    }
}