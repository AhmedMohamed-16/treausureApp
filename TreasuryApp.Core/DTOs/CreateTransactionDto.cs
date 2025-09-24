using System;
using System.ComponentModel.DataAnnotations;
using TreasuryApp.Core.Models;

namespace TreasuryApp.Core.DTOs
{
    public class CreateTransactionDto
    {
        [Required]
        public decimal Amount { get; set; }

        [Required]
        public TransactionType Type { get; set; }

        [Required]
        public int CounterpartyId { get; set; }

        [Required]
        public int CurrencyId { get; set; }

        public int? SafeId { get; set; }
        public int? BankAccountId { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string CreatedBy { get; set; }
        public string Description { get; set; }
    }
}