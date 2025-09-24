using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TreasuryApp.Core.Models
{
    /// <summary>
    /// Represents a counterparty in a transaction.
    /// </summary>
    public class Counterparty
    {
        /// <summary>
        /// Unique identifier for the counterparty.
        /// </summary>
        [Key]
        public int CounterpartyId { get; set; }

        /// <summary>
        /// Name of the counterparty.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        /// <summary>
        /// Type of the counterparty.
        /// </summary>
        [Required]
        public CounterpartyType Type { get; set; }

        /// <summary>
        /// Transactions involving this counterparty.
        /// </summary>
        public ICollection<Transaction> Transactions { get; set; }
    }

    /// <summary>
    /// Counterparty types.
    /// </summary>
    public enum CounterpartyType
    {
        Client,
        Supplier,
        Employee,
        Beneficiary
    }
}