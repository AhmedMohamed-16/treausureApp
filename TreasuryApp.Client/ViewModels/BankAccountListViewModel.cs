using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TreasuryApp.Client.ViewModels
{
    public partial class BankAccountListViewModel : ObservableObject
    {
        [ObservableProperty] private ObservableCollection<BankAccountItem> bankAccounts = new();

        public class BankAccountItem
        {
            public string Name { get; set; }
            public decimal Balance { get; set; }
            public string Currency { get; set; }
        }
    }
}
