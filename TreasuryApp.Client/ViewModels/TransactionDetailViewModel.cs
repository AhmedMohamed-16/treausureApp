using System;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TreasuryApp.Client.ViewModels
{
    public partial class TransactionDetailViewModel : ObservableObject
    {
        [ObservableProperty] private decimal amount;
        [ObservableProperty] private string counterparty;
        [ObservableProperty] private string description;
        [ObservableProperty] private DateTime date;
        [ObservableProperty] private AttachmentItem[] attachments;

        public class AttachmentItem
        {
            public string FileName { get; set; }
            public string Url { get; set; }
            public Bitmap Thumbnail { get; set; }
        }
    }
}
