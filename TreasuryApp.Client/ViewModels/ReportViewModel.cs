using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using System.IO;
using System;
using TreasuryApp.Client.Services;

namespace TreasuryApp.Client.ViewModels
{
    public partial class ReportViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        public ReportViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [ObservableProperty] private ObservableCollection<string> reportTypes = new();
        [ObservableProperty] private string selectedReportType;
        [ObservableProperty] private ObservableCollection<ReportItem> reports = new();
        [ObservableProperty] private DateTime fromDate = DateTime.Today.AddDays(-7);
        [ObservableProperty] private DateTime toDate = DateTime.Today;

        [RelayCommand]
        private void GenerateReport()
        {
            // TODO: Implement report generation logic
        }

        [RelayCommand]
        public async Task ExportTransactions(string format)
        {
            var url = $"/api/reports/export/transactions?from={FromDate:yyyy-MM-dd}&to={ToDate:yyyy-MM-dd}&format={format}";
            var bytes = await _apiService.ExportTransactionsAsync(url);
            if (bytes != null)
            {
                var fileName = format == "excel" ? "transactions.xlsx" : "transactions.pdf";
                var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);
                await File.WriteAllBytesAsync(path, bytes);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(path) { UseShellExecute = true });
            }
        }

        public class ReportItem
        {
            public string Title { get; set; }
            public string Content { get; set; }
        }
    }
}
