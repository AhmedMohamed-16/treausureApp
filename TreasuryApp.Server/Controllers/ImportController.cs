using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using TreasuryApp.Core.DTOs;

namespace TreasuryApp.Server.Controllers
{
    [ApiController]
    [Route("api/imports")]
    [Authorize(Roles = "Manager")]
    public class ImportController : ControllerBase
    {
        [HttpPost("transactions")]
        public async Task<IActionResult> ImportTransactions(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded.");

            var preview = new ImportPreviewDto();
            var transactions = new List<CreateTransactionDto>();
            var errors = new List<string>();
            var warnings = new List<string>();

            if (file.FileName.EndsWith(".csv"))
            {
                using var reader = new StreamReader(file.OpenReadStream());
                using var csv = new CsvReader(reader, new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture));
                try
                {
                    var rows = csv.GetRecords<CreateTransactionDto>();
                    foreach (var row in rows)
                    {
                        // Validate row (example: required fields)
                        if (string.IsNullOrWhiteSpace(row.Description))
                            errors.Add($"Missing Description in row: {row}");
                        // Add more validation as needed
                        transactions.Add(row);
                    }
                }
                catch (System.Exception ex)
                {
                    errors.Add($"CSV parse error: {ex.Message}");
                }
            }
            else if (file.FileName.EndsWith(".xlsx"))
            {
                using var stream = file.OpenReadStream();
                using var package = new ExcelPackage(stream);
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;
                for (int row = 2; row <= rowCount; row++)
                {
                    var dto = new CreateTransactionDto
                    {
                        Description = worksheet.Cells[row, 1].Text,
                        Amount = decimal.TryParse(worksheet.Cells[row, 2].Text, out var amt) ? amt : 0,
                        // Add other fields as needed
                    };
                    if (string.IsNullOrWhiteSpace(dto.Description))
                        errors.Add($"Missing Description in row {row}");
                    transactions.Add(dto);
                }
            }
            else
            {
                return BadRequest("Unsupported file type.");
            }

            preview.Transactions = transactions;
            preview.Errors = errors;
            preview.Warnings = warnings;
            return Ok(preview);
        }
    }

    public class ImportPreviewDto
    {
        public List<CreateTransactionDto> Transactions { get; set; }
        public List<string> Errors { get; set; }
        public List<string> Warnings { get; set; }
    }
}
