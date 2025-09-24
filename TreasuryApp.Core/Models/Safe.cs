using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TreasuryApp.Core.Models
{
    /// <summary>
    /// Represents a physical safe for storing cash or valuables.
    /// </summary>
    public class Safe
    {
        /// <summary>
        /// Unique identifier for the safe.
        /// </summary>
        [Key]
        public int SafeId { get; set; }

        /// <summary>
        /// Name or code of the safe.
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        /// <summary>
        /// Location of the safe.
        /// </summary>
        [MaxLength(200)]
        public string Location { get; set; }

        /// <summary>
        /// Transactions associated with this safe.
        /// </summary>
        public ICollection<Transaction> Transactions { get; set; }

        /// <summary>
        /// Balance amount in the safe.
        /// </summary>
        public decimal Balance { get; set; }

        /// <summary>
        /// Identifier for the currency used in the safe.
        /// </summary>
        public int CurrencyId { get; set; }
    }
}