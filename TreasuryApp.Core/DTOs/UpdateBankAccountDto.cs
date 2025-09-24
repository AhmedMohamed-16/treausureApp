namespace TreasuryApp.Core.DTOs
{
    public class UpdateBankAccountDto
    {
        public string Name { get; set; }
        public string Number { get; set; }
        public string BankName { get; set; }
        public string Currency { get; set; }
        public decimal? InitialBalance { get; set; }
        // Add other properties as needed
    }
}
