using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TreasuryApp.Core.DTOs;
using TreasuryApp.Core.Models;
using TreasuryApp.Core.Services;
using TreasuryApp.Data;

namespace TreasuryApp.Data.Services
{
    public class SafeService : ISafeService
    {
        private readonly TreasuryDbContext _db;

        public SafeService(TreasuryDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<SafeDto>> GetAllAsync()
        {
            var safes = await _db.Safes.ToListAsync();
            return safes.Select(s => new SafeDto
            {
                SafeId = s.SafeId,
                Name = s.Name,
                Location = s.Location
            });
        }

        public async Task<SafeDto> GetByIdAsync(int safeId)
        {
            var safe = await _db.Safes.FindAsync(safeId);
            if (safe == null) return null;
            return new SafeDto
            {
                SafeId = safe.SafeId,
                Name = safe.Name,
                Location = safe.Location
            };
        }

        public async Task<SafeDto> CreateAsync(CreateSafeDto dto)
        {
            var safe = new Safe
            {
                Name = dto.Name,
                Location = dto.Location
            };
            await _db.Safes.AddAsync(safe);
            await _db.SaveChangesAsync();
            return new SafeDto
            {
                SafeId = safe.SafeId,
                Name = safe.Name,
                Location = safe.Location
            };
        }
    }
}