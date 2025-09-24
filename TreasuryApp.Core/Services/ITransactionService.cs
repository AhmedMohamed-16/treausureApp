using System.Collections.Generic;
using System.Threading.Tasks;
using TreasuryApp.Core.Models;
using TreasuryApp.Core.DTOs;

namespace TreasuryApp.Core.Services
{
    /// <summary>
    /// Service for transaction operations.
    /// </summary>
    public interface ITransactionService
    {
        /// <summary>
        /// Creates a new transaction.
        /// </summary>
        Task<TransactionDto> CreateTransactionAsync(CreateTransactionDto dto);

        /// <summary>
        /// Gets a transaction by its ID.
        /// </summary>
        Task<TransactionDto> GetByIdAsync(int transactionId);

        /// <summary>
        /// Queries transactions by filter.
        /// </summary>
        Task<IEnumerable<TransactionDto>> QueryAsync(TransactionQueryDto query);

        /// <summary>
        /// Approves a transaction.
        /// </summary>
        Task<bool> ApproveAsync(int transactionId);

        /// <summary>
        /// Rejects a transaction.
        /// </summary>
        Task<bool> RejectAsync(int transactionId);

        /// <summary>
        /// Creates a transfer transaction.
        /// </summary>
        Task<TransactionDto> CreateTransferAsync(CreateTransferDto dto);
    }
}