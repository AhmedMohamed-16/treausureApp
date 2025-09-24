using System;
using System.ComponentModel.DataAnnotations;
using TreasuryApp.Core.Models;

namespace TreasuryApp.Core.DTOs
{
    public class UpdateTransactionDto
    {
        [Required]
        public decimal Amount { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [Required]
        public TransactionStatus Status { get; set; }

        public int? SafeId { get; set; }
        public int? BankAccountId { get; set; }
        public int CounterpartyId { get; set; }
        public int CurrencyId { get; set; }
        public DateTime Date { get; set; }
    }
}