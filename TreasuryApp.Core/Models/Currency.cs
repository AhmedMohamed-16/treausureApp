using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TreasuryApp.Core.Models
{
    /// <summary>
    /// Represents a currency.
    /// </summary>
    public class Currency
    {
        /// <summary>
        /// Unique identifier for the currency.
        /// </summary>
        [Key]
        public int CurrencyId { get; set; }

        /// <summary>
        /// ISO code of the currency (e.g., USD, EUR).
        /// </summary>
        [Required]
        [MaxLength(3)]
        public string Code { get; set; }

        /// <summary>
        /// Currency name.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }

        /// <summary>
        /// Symbol of the currency.
        /// </summary>
        [MaxLength(10)]
        public string Symbol { get; set; }

        /// <summary>
        /// Bank accounts using this currency.
        /// </summary>
        public ICollection<BankAccount> BankAccounts { get; set; }
    }
}