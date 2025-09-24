using System.Threading.Tasks;
using TreasuryApp.Core.DTOs;
using TreasuryApp.Core.Services;
using TreasuryApp.Data;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TreasuryApp.Core.Models;
using TreasuryApp.Core.Models; // Added using directive for TransactionStatus

namespace TreasuryApp.Data.Services
{
    public class ReportService : IReportService
    {
        private readonly TreasuryDbContext _db;

        public ReportService(TreasuryDbContext db)
        {
            _db = db;
        }

        public async Task<ReportDto> GenerateFinancialReportAsync(ReportQueryDto query)
        {
            // Example: Sum of approved transactions in date range
            var transactions = _db.Transactions
                .Where(t => t.Status == TransactionStatus.Approved);

            if (query.FromDate.HasValue)
                transactions = transactions.Where(t => t.Date >= query.FromDate.Value);
            if (query.ToDate.HasValue)
                transactions = transactions.Where(t => t.Date <= query.ToDate.Value);

            var total = await transactions.SumAsync(t => t.Amount);

            return new ReportDto
            {
                Title = "Financial Report",
                TotalAmount = total
            };
        }

        public async Task<ReportDto> GenerateTransactionReportAsync(TransactionQueryDto query)
        {
            var transactions = _db.Transactions.AsQueryable();

            if (query.Type.HasValue)
                transactions = transactions.Where(t => t.Type == query.Type.Value);
            if (query.Status.HasValue)
                transactions = transactions.Where(t => t.Status == query.Status.Value);
            if (query.FromDate.HasValue)
                transactions = transactions.Where(t => t.Date >= query.FromDate.Value);
            if (query.ToDate.HasValue)
                transactions = transactions.Where(t => t.Date <= query.ToDate.Value);

            var count = await transactions.CountAsync();
            var total = await transactions.SumAsync(t => t.Amount);

            return new ReportDto
            {
                Title = "Transaction Report",
                TotalAmount = total,
                TransactionCount = count
            };
        }

        public async Task<IEnumerable<TransactionDto>> GetTransactionsAsync(DateTime from, DateTime to)
        {
            var transactions = await _db.Transactions
                .Where(t => t.Date >= from && t.Date <= to)
                .Include(t => t.BankAccount)
                .Include(t => t.Safe)
                .ToListAsync();
            return transactions.Select(t => new TransactionDto
            {
                TransactionId = t.TransactionId,
                Amount = t.Amount,
                Type = t.Type,
                Status = t.Status,
                Description = t.Description,
                // Add other properties as needed
            });
        }
    }
}