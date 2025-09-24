using System;

namespace TreasuryApp.Core.DTOs
{
    public class AttachmentDto
    {
        public int AttachmentId { get; set; }
        public string FileName { get; set; }
        public string Url { get; set; }
        public DateTime UploadedAt { get; set; }
    }
}
