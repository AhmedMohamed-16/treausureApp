using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TreasuryApp.Client.ViewModels
{
    public partial class SafeListViewModel : ObservableObject
    {
        [ObservableProperty] private ObservableCollection<SafeItem> safes = new();

        public class SafeItem
        {
            public string Name { get; set; }
            public decimal Balance { get; set; }
        }
    }
}
