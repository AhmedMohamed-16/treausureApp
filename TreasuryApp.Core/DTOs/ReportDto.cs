namespace TreasuryApp.Core.DTOs
{
    public class ReportDto
    {
        public string Title { get; set; }
        public decimal TotalAmount { get; set; }
        public int TransactionCount { get; set; }
    }
}