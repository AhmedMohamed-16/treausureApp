using System;
using System.ComponentModel.DataAnnotations;

namespace TreasuryApp.Core.Models
{
    /// <summary>
    /// Represents an audit log entry for entity changes.
    /// </summary>
    public class AuditLog
    {
        [Key]
        public int AuditLogId { get; set; }

        public DateTime Timestamp { get; set; }

        [MaxLength(100)]
        public string UserName { get; set; }

        [MaxLength(100)]
        public string EntityName { get; set; }

        [MaxLength(20)]
        public string Action { get; set; } // Added, Modified, Deleted

        public string BeforeJson { get; set; }
        public string AfterJson { get; set; }

        public int TransactionId { get; set; }
        public Transaction Transaction { get; set; }
    }
}