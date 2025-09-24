using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using TreasuryApp.Core.Models;
namespace TreasuryApp.Core.Models
{
    /// <summary>
    /// Represents a financial transaction.
    /// </summary>
    public class Transaction
    {
        /// <summary>
        /// Unique identifier for the transaction.
        /// </summary>
        [Key]
        public int TransactionId { get; set; }

        /// <summary>
        /// Date of the transaction.
        /// </summary>
        [Required]
        public DateTime Date { get; set; }

        /// <summary>
        /// Amount of the transaction.
        /// </summary>
        [Required]
        public decimal Amount { get; set; }

        /// <summary>
        /// Type of the transaction.
        /// </summary>
        [Required]
        public TransactionType Type { get; set; }

        /// <summary>
        /// Status of the transaction.
        /// </summary>
        [Required]
        public TransactionStatus Status { get; set; }

        /// <summary>
        /// Safe involved in the transaction (optional).
        /// </summary>
        public int? SafeId { get; set; }
        public Safe Safe { get; set; }

        /// <summary>
        /// Bank account involved in the transaction (optional).
        /// </summary>
        public int? BankAccountId { get; set; }
        public BankAccount BankAccount { get; set; }

        /// <summary>
        /// Counterparty involved in the transaction.
        /// </summary>
        public int CounterpartyId { get; set; }
        public Counterparty Counterparty { get; set; }

        /// <summary>
        /// Currency of the transaction.
        /// </summary>
        public int CurrencyId { get; set; }
        public Currency Currency { get; set; }

        /// <summary>
        /// Attachments related to the transaction.
        /// </summary>
        public ICollection<Attachment> Attachments { get; set; }

        /// <summary>
        /// Audit logs for the transaction.
        /// </summary>
        public ICollection<AuditLog> AuditLogs { get; set; }

        /// <summary>
        /// Description of the transaction.
        /// </summary>
        public string Description { get; set; }
    }

    /// <summary>
    /// Transaction types.
    /// </summary>
    public enum TransactionType
    {
        Receipt,
        Payment,
        Transfer
    }

    /// <summary>
    /// Transaction status.
    /// </summary>
    public enum TransactionStatus
    {
        Pending,
        Approved,
        Rejected
    }
}