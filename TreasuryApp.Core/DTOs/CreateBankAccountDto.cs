using System.ComponentModel.DataAnnotations;

namespace TreasuryApp.Core.DTOs
{
    public class CreateBankAccountDto
    {
        [Required]
        public string BankName { get; set; }
        [Required]
        public string AccountNumber { get; set; }
        [Required]
        public int CurrencyId { get; set; }
    }
}