using System.Collections.ObjectModel;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TreasuryApp.Client.Services;
using TreasuryApp.Core.DTOs;

namespace TreasuryApp.Client.ViewModels
{
    public partial class ImportViewModel : ObservableObject
    {
        private readonly ApiService _apiService;
        [ObservableProperty] private string selectedFileName;
        [ObservableProperty] private ObservableCollection<CreateTransactionDto> previewTransactions = new();
        [ObservableProperty] private ObservableCollection<string> previewErrors = new();
        [ObservableProperty] private bool canConfirmImport;
        private string _filePath;

        public ImportViewModel(ApiService apiService)
        {
            _apiService = apiService;
        }

        [RelayCommand]
        public async Task SelectFile()
        {
            var dialog = new OpenFileDialog
            {
                AllowMultiple = false,
                Filters = { new FileDialogFilter { Name = "CSV/Excel", Extensions = { "csv", "xlsx" } } }
            };
            var result = await dialog.ShowAsync(null);
            if (result != null && result.Length > 0)
            {
                SelectedFileName = Path.GetFileName(result[0]);
                _filePath = result[0];
            }
        }

        [RelayCommand]
        public async Task Upload()
        {
            if (string.IsNullOrEmpty(_filePath)) return;
            var preview = await _apiService.ImportTransactionsAsync(_filePath, SelectedFileName);
            if (preview != null)
            {
                PreviewTransactions.Clear();
                PreviewErrors.Clear();
                foreach (var t in preview.Transactions)
                    PreviewTransactions.Add(t);
                foreach (var err in preview.Errors)
                    PreviewErrors.Add(err);
                CanConfirmImport = true;
            }
        }

        [RelayCommand]
        public async Task ConfirmImport()
        {
            // Implement actual import logic (e.g., send previewTransactions to server)
            // For now, just clear preview
            PreviewTransactions.Clear();
            PreviewErrors.Clear();
            CanConfirmImport = false;
        }
    }

    public class ImportPreviewDto
    {
        public ObservableCollection<CreateTransactionDto> Transactions { get; set; }
        public ObservableCollection<string> Errors { get; set; }
        public ObservableCollection<string> Warnings { get; set; }
    }
}
