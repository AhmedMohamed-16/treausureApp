using System;
using System.ComponentModel.DataAnnotations;

namespace TreasuryApp.Core.Models
{
    /// <summary>
    /// Represents an attachment for a transaction.
    /// </summary>
    public class Attachment
    {
        /// <summary>
        /// Unique identifier for the attachment.
        /// </summary>
        [Key]
        public int AttachmentId { get; set; }

        /// <summary>
        /// File name of the attachment.
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string FileName { get; set; }

        /// <summary>
        /// File path or URL.
        /// </summary>
        [Required]
        [MaxLength(500)]
        public string FilePath { get; set; }

        /// <summary>
        /// Date the attachment was uploaded.
        /// </summary>
        public DateTime UploadedAt { get; set; }

        /// <summary>
        /// Transaction associated with the attachment.
        /// </summary>
        public int TransactionId { get; set; }
        public Transaction Transaction { get; set; }
    }
}