using System.Threading.Tasks;
using TreasuryApp.Core.DTOs;

namespace TreasuryApp.Core.Services
{
    /// <summary>
    /// Service for generating reports.
    /// </summary>
    public interface IReportService
    {
        /// <summary>
        /// Generates a financial report.
        /// </summary>
        Task<ReportDto> GenerateFinancialReportAsync(ReportQueryDto query);

        /// <summary>
        /// Generates a transaction report.
        /// </summary>
        Task<ReportDto> GenerateTransactionReportAsync(TransactionQueryDto query);

        /// <summary>
        /// Gets the transactions asynchronously.
        /// </summary>
        Task<IEnumerable<TransactionDto>> GetTransactionsAsync(DateTime from, DateTime to);
    }
}