using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TreasuryApp.Core.Services;
using TreasuryApp.Core.DTOs;
using QuestPDF.Infrastructure;
using QuestPDF.Fluent;
using ClosedXML.Excel;

namespace TreasuryApp.Server.Controllers
{
    [ApiController]
    [Route("api/reports")]
    [Authorize(Roles = "Manager,Accountant")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;

        public ReportsController(IReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpPost("financial")]
        public async Task<IActionResult> Financial([FromBody] ReportQueryDto query)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var report = await _reportService.GenerateFinancialReportAsync(query);
            return Ok(report);
        }

        [HttpPost("transactions")]
        public async Task<IActionResult> Transactions([FromBody] TransactionQueryDto query)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var report = await _reportService.GenerateTransactionReportAsync(query);
            return Ok(report);
        }
         [HttpGet("export/transactions")]
        public async Task<IActionResult> ExportTransactions([FromQuery] DateTime from, [FromQuery] DateTime to, [FromQuery] string format = "excel")
        {
            var transactions = await _reportService.GetTransactionsAsync(from, to);

            if (format == "excel")
            {
                using var workbook = new XLWorkbook();
                var ws = workbook.Worksheets.Add("Transactions");
                ws.Cell(1, 1).Value = "Date";
                ws.Cell(1, 2).Value = "Description";
                ws.Cell(1, 3).Value = "Amount";
                // Add more columns as needed

                int row = 2;
                foreach (var t in transactions)
                {
                    ws.Cell(row, 1).Value = t.Date;
                    ws.Cell(row, 2).Value = t.Description;
                    ws.Cell(row, 3).Value = t.Amount;
                    row++;
                }

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                stream.Position = 0;
                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "transactions.xlsx");
            }
            else if (format == "pdf")
            {
                var pdfStream = new MemoryStream();
                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Margin(20);
                        page.Content().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(100);
                                columns.RelativeColumn();
                                columns.ConstantColumn(80);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Date");
                                header.Cell().Element(CellStyle).Text("Description");
                                header.Cell().Element(CellStyle).Text("Amount");
                            });

                            foreach (var t in transactions)
                            {
                                table.Cell().Element(CellStyle).Text(t.Date.ToShortDateString());
                                table.Cell().Element(CellStyle).Text(t.Description);
                                table.Cell().Element(CellStyle).Text(t.Amount.ToString("F2"));
                            }
                        });
                    });
                });

                document.GeneratePdf(pdfStream);
                pdfStream.Position = 0;
                return File(pdfStream.ToArray(), "application/pdf", "transactions.pdf");
            }
            else
            {
                return BadRequest("Invalid format.");
            }
        }

        private IContainer CellStyle(IContainer container) => container.PaddingVertical(5).PaddingHorizontal(10);
    }
}