using System.Collections.Generic;
using System.Threading.Tasks;
using TreasuryApp.Core.Models;
using TreasuryApp.Core.DTOs;

namespace TreasuryApp.Core.Services
{
    /// <summary>
    /// Service for safe operations.
    /// </summary>
    public interface ISafeService
    {
        /// <summary>
        /// Gets all safes.
        /// </summary>
        Task<IEnumerable<SafeDto>> GetAllAsync();

        /// <summary>
        /// Gets a safe by ID.
        /// </summary>
        Task<SafeDto> GetByIdAsync(int safeId);

        /// <summary>
        /// Creates a new safe.
        /// </summary>
        Task<SafeDto> CreateAsync(CreateSafeDto dto);
    }
}