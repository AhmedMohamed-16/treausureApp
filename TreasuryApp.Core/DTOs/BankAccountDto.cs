namespace TreasuryApp.Core.DTOs
{
    public class BankAccountDto
    {
        public int BankAccountId { get; set; }
        public string BankName { get; set; }
        public string AccountNumber { get; set; }
        public int CurrencyId { get; set; }
        public string CurrencyCode { get; set; }
    }
}