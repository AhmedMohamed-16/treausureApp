using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TreasuryApp.Core.Models
{
    /// <summary>
    /// Represents a bank account.
    /// </summary>
    public class BankAccount
    {
        /// <summary>
        /// Unique identifier for the bank account.
        /// </summary>
        [Key]
        public int BankAccountId { get; set; }

        /// <summary>
        /// Bank name.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string BankName { get; set; }

        /// <summary>
        /// Account number.
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string AccountNumber { get; set; }

        /// <summary>
        /// Currency of the account.
        /// </summary>
        [Required]
        public int CurrencyId { get; set; }
        public Currency Currency { get; set; }

        /// <summary>
        /// Transactions associated with this bank account.
        /// </summary>
        public ICollection<Transaction> Transactions { get; set; }

        /// <summary>
        /// Balance of the bank account.
        /// </summary>
        public decimal Balance { get; set; }
    }
}