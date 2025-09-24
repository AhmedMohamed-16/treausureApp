namespace TreasuryApp.Core.DTOs
{
    public class BalanceItemDto
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public int CurrencyId { get; set; }
        public decimal Balance { get; set; }
    }

    public class CashflowItemDto
    {
        public DateTime Date { get; set; }
        public decimal Inflow { get; set; }
        public decimal Outflow { get; set; }
    }
}
