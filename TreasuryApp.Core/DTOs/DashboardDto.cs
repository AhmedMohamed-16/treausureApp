namespace TreasuryApp.Core.DTOs
{
    public class DashboardDto
    {
        public int TotalTransactions { get; set; }
        public decimal TotalAmount { get; set; }
        public int BankAccountsCount { get; set; }
        public int SafesCount { get; set; }
    }
}
