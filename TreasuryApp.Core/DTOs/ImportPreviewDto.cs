using System.Collections.Generic;
namespace TreasuryApp.Core.DTOs
{
    public class ImportPreviewDto
    {
        public List<CreateTransactionDto> Transactions { get; set; }
        public List<string> Errors { get; set; }
    }
}
