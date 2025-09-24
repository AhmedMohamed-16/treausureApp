using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace TreasuryApp.Client.ViewModels
{
    public partial class AuditLogViewModel : ObservableObject
    {
        [ObservableProperty] private ObservableCollection<AuditLogItem> auditLogs = new();

        public class AuditLogItem
        {
            public DateTime Date { get; set; }
            public string User { get; set; }
            public string Action { get; set; }
            public string BeforeJson { get; set; }
            public string AfterJson { get; set; }
        }
    }
}
