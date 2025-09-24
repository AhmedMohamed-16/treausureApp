using System;
using TreasuryApp.Core.Models;

namespace TreasuryApp.Core.DTOs
{
    public class TransactionDto
    {
        public int TransactionId { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; }
        public TransactionStatus Status { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; }
        // Add other properties as needed
    }
}