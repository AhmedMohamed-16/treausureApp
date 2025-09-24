using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using OxyPlot;
using OxyPlot.Series;
using TreasuryApp.Client.Services;
using Avalonia.Controls;
using TreasuryApp.Core.DTOs;
using System.Linq;
using TreasuryApp.Client.Views; // Fix reference to TransactionDetailView: use correct namespaces or types, or replace with navigation logic as needed

namespace TreasuryApp.Client.ViewModels
{
    public partial class DashboardViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        [ObservableProperty] private decimal totalBalance;
        [ObservableProperty] private decimal cashBalance;
        [ObservableProperty] private decimal bankBalance;
        [ObservableProperty] private PlotModel cashflowPlotModel;
        [ObservableProperty] private ObservableCollection<TransactionDto> recentTransactions = new();
        [ObservableProperty] private ObservableCollection<BalanceItemDto> balances = new();
        [ObservableProperty] private ObservableCollection<CashflowItemDto> cashflow = new();

        public DashboardViewModel(ApiService apiService)
        {
            _apiService = apiService;
            LoadDashboard();
        }

        private async void LoadDashboard()
        {
            await LoadBalances();
            await LoadCashflow();
            await LoadRecentTransactions();
        }

        private async Task LoadBalances()
        {
            var data = await _apiService.GetDashboardBalancesAsync();
            Balances.Clear();
            foreach (var item in data)
                Balances.Add(item);
        }

        private async Task LoadCashflow()
        {
            var data = await _apiService.GetDashboardCashflowAsync();
            Cashflow.Clear();
            foreach (var item in data)
                Cashflow.Add(item);
            // Optionally update chart here
        }

        private async Task LoadRecentTransactions()
        {
            // You may need to add a method to ApiService for recent transactions if not present
            var resp = await _apiService.GetDashboardAsync(); // Example usage, adjust as needed
            RecentTransactions.Clear();
            // If resp contains Items, add them
            // foreach (var tx in resp.Items)
            //     RecentTransactions.Add(tx);
        }

        public void RecentTransactionSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0 && e.AddedItems[0] is TransactionDto tx)
            {
                // Open detail view (replace with your navigation logic)
                var detail = new TransactionDetailView { DataContext = tx };
                var window = (Window)sender;
                window.Content = detail;
            }
        }
    }
}