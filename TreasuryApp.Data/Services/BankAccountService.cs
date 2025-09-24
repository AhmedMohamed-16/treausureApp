using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TreasuryApp.Core.DTOs; 
using TreasuryApp.Core.Services;
using TreasuryApp.Data;
using TreasuryApp.Core.Models;
namespace TreasuryApp.Data.Services
{
    public class BankAccountService : TreasuryApp.Core.Services.IBankAccountService
    {
        private readonly TreasuryDbContext _db;

        public BankAccountService(TreasuryDbContext db)
        {
            _db = db;
        }

        public async Task<IEnumerable<BankAccountDto>> GetAllAsync()
        {
            var accounts = await _db.BankAccounts.Include(b => b.Currency).ToListAsync();
            return accounts.Select(a => new BankAccountDto
            {
                BankAccountId = a.BankAccountId,
                BankName = a.BankName,
                AccountNumber = a.AccountNumber,
                CurrencyId = a.CurrencyId,
                CurrencyCode = a.Currency?.Code
            });
        }

        public async Task<BankAccountDto> GetByIdAsync(int bankAccountId)
        {
            var account = await _db.BankAccounts.Include(b => b.Currency).FirstOrDefaultAsync(b => b.BankAccountId == bankAccountId);
            if (account == null) return null;
            return new BankAccountDto
            {
                BankAccountId = account.BankAccountId,
                BankName = account.BankName,
                AccountNumber = account.AccountNumber,
                CurrencyId = account.CurrencyId,
                CurrencyCode = account.Currency?.Code
            };
        }

        public async Task<BankAccountDto> CreateAsync(CreateBankAccountDto dto)
        {
            var account = new BankAccount
            {
                BankName = dto.BankName,
                AccountNumber = dto.AccountNumber,
                CurrencyId = dto.CurrencyId
            };
            await _db.BankAccounts.AddAsync(account);
            await _db.SaveChangesAsync();
            return new BankAccountDto
            {
                BankAccountId = account.BankAccountId,
                BankName = account.BankName,
                AccountNumber = account.AccountNumber,
                CurrencyId = account.CurrencyId
            };
        }

        public async Task<BankAccountDto> UpdateAsync(int id, UpdateBankAccountDto dto)
        {
            var account = await _db.BankAccounts.FindAsync(id);
            if (account == null) return null;
            account.BankName = dto.BankName;
            account.AccountNumber = dto.Number;
            account.CurrencyId = _db.Currencies.FirstOrDefault(c => c.Code == dto.Currency)?.CurrencyId ?? account.CurrencyId;
            // Optionally update InitialBalance or other fields
            await _db.SaveChangesAsync();
            return new BankAccountDto
            {
                BankAccountId = account.BankAccountId,
                BankName = account.BankName,
                AccountNumber = account.AccountNumber,
                CurrencyId = account.CurrencyId
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var account = await _db.BankAccounts.FindAsync(id);
            if (account == null) return false;
            _db.BankAccounts.Remove(account);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}