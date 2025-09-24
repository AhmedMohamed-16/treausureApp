namespace TreasuryApp.Core.DTOs
{
    public class CreateTransferDto
    {
        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public int SourceBankAccountId { get; set; }
        public int TargetBankAccountId { get; set; }
        public int CurrencyId { get; set; }
        public int CounterpartyId { get; set; }
        public DateTime Date { get; set; }
        public string CreatedBy { get; set; }
        // Add other fields as needed
    }
}
