using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TreasuryApp.Client.Services;
using TreasuryApp.Core.DTOs;

namespace TreasuryApp.Client.ViewModels
{
    public partial class ApprovalsViewModel : ObservableObject
    {
        private readonly ApiService _apiService;

        [ObservableProperty] private ObservableCollection<ApprovalItem> pendingItems = new();
        [ObservableProperty] private ObservableCollection<ApprovalItem> selectedItems = new();
        [ObservableProperty] private ApprovalItem detailItem;
        [ObservableProperty] private string approvalComment;
        [ObservableProperty] private string detailResultMessage;
        [ObservableProperty] private string detailErrorMessage;
        public bool IsDetailOpen { get; set; }

        public bool CanBulkAction => SelectedItems != null && SelectedItems.Count > 0;

        public ApprovalsViewModel(ApiService apiService)
        {
            _apiService = apiService;
            LoadPending();
        }

        private async void LoadPending()
        {
            var items = await _apiService.GetPendingApprovalsAsync();
            PendingItems.Clear();
            foreach (var item in items)
                PendingItems.Add(item);
        }

        public void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.AddedItems.Count > 0 && e.AddedItems[0] is ApprovalItem item)
            {
                DetailItem = item;
                IsDetailOpen = true;
                ApprovalComment = string.Empty;
                DetailResultMessage = string.Empty;
                DetailErrorMessage = string.Empty;
            }
        }

        [RelayCommand]
        public async Task BulkApprove()
        {
            foreach (var item in SelectedItems.ToList())
            {
                await ApproveItem(item.Id, "Bulk approved");
                PendingItems.Remove(item);
            }
        }

        [RelayCommand]
        public async Task BulkReject()
        {
            foreach (var item in SelectedItems.ToList())
            {
                await RejectItem(item.Id, "Bulk rejected");
                PendingItems.Remove(item);
            }
        }

        [RelayCommand]
        public async Task ApproveDetail()
        {
            if (DetailItem != null)
            {
                var success = await ApproveItem(DetailItem.Id, ApprovalComment);
                if (success)
                {
                    DetailResultMessage = "Approved.";
                    PendingItems.Remove(DetailItem);
                    IsDetailOpen = false;
                }
                else
                {
                    DetailErrorMessage = "Approval failed.";
                }
            }
        }

        [RelayCommand]
        public async Task RejectDetail()
        {
            if (DetailItem != null)
            {
                var success = await RejectItem(DetailItem.Id, ApprovalComment);
                if (success)
                {
                    DetailResultMessage = "Rejected.";
                    PendingItems.Remove(DetailItem);
                    IsDetailOpen = false;
                }
                else
                {
                    DetailErrorMessage = "Rejection failed.";
                }
            }
        }

        [RelayCommand]
        public void CloseDetail()
        {
            IsDetailOpen = false;
            DetailItem = null;
            ApprovalComment = string.Empty;
            DetailResultMessage = string.Empty;
            DetailErrorMessage = string.Empty;
        }

        private async Task<bool> ApproveItem(int id, string comment)
        {
            return await _apiService.ApproveAsync(id, comment);
        }

        private async Task<bool> RejectItem(int id, string comment)
        {
            return await _apiService.RejectAsync(id, comment);
        }
    }
}