using System;

namespace TreasuryApp.Core.DTOs
{
    public class ReportQueryDto
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}