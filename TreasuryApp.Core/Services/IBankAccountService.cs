using System.Collections.Generic;
using System.Threading.Tasks;
using TreasuryApp.Core.Models;
using TreasuryApp.Core.DTOs;

namespace TreasuryApp.Core.Services
{
    /// <summary>
    /// Service for bank account operations.
    /// </summary>
    public interface IBankAccountService
    {
        /// <summary>
        /// Gets all bank accounts.
        /// </summary>
        Task<IEnumerable<BankAccountDto>> GetAllAsync();

        /// <summary>
        /// Gets a bank account by ID.
        /// </summary>
        Task<BankAccountDto> GetByIdAsync(int bankAccountId);

        /// <summary>
        /// Creates a new bank account.
        /// </summary>
        Task<BankAccountDto> CreateAsync(CreateBankAccountDto dto);

        /// <summary>
        /// Updates an existing bank account.
        /// </summary>
        Task<BankAccountDto> UpdateAsync(int id, UpdateBankAccountDto dto);

        /// <summary>
        /// Deletes a bank account.
        /// </summary>
        Task<bool> DeleteAsync(int id);
    }
}