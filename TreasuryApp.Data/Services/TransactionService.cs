using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TreasuryApp.Core.Models;
using TreasuryApp.Core.Services;
using TreasuryApp.Core.DTOs;
using TreasuryApp.Data;

namespace TreasuryApp.Data.Services
{
    /// <summary>
    /// Implementation of ITransactionService using EF Core.
    /// </summary>
    public class TransactionService : ITransactionService
    {
        private readonly TreasuryDbContext _db;

        public TransactionService(TreasuryDbContext db)
        {
            _db = db;
        }

        public async Task<TransactionDto> CreateTransactionAsync(CreateTransactionDto dto)
        {
            using var tx = await _db.Database.BeginTransactionAsync();

            var transaction = new Transaction
            {
                Date = dto.Date,
                Amount = dto.Amount,
                Type = dto.Type,
                Status = TransactionStatus.Pending,
                SafeId = dto.SafeId,
                BankAccountId = dto.BankAccountId,
                CounterpartyId = dto.CounterpartyId,
                CurrencyId = dto.CurrencyId
            };

            await _db.Transactions.AddAsync(transaction);

            // Update balances
            if (dto.BankAccountId.HasValue)
            {
                var account = await _db.BankAccounts.FindAsync(dto.BankAccountId.Value);
                if (account != null)
                {
                    account.Balance += (dto.Type == TransactionType.Receipt ? dto.Amount : -dto.Amount);
                    _db.BankAccounts.Update(account);
                }
            }
            if (dto.SafeId.HasValue)
            {
                var safe = await _db.Safes.FindAsync(dto.SafeId.Value);
                if (safe != null)
                {
                    safe.Balance += (dto.Type == TransactionType.Receipt ? dto.Amount : -dto.Amount);
                    _db.Safes.Update(safe);
                }
            }

            // Audit log
            var audit = new AuditLog
            {
                Timestamp = DateTime.UtcNow,
                UserName = dto.CreatedBy,
                Action = $"Created transaction {dto.Type} for {dto.Amount}",
                Transaction = transaction
            };
            await _db.AuditLogs.AddAsync(audit);

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return new TransactionDto
            {
                TransactionId = transaction.TransactionId,
                Amount = transaction.Amount,
                Type = transaction.Type,
                Status = transaction.Status,
                Date = transaction.Date
            };
        }

        public async Task<TransactionDto> GetByIdAsync(int transactionId)
        {
            var transaction = await _db.Transactions
                .Include(t => t.Counterparty)
                .Include(t => t.Currency)
                .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

            if (transaction == null) return null;

            return new TransactionDto
            {
                TransactionId = transaction.TransactionId,
                Amount = transaction.Amount,
                Type = transaction.Type,
                Status = transaction.Status,
                Date = transaction.Date
            };
        }

        public async Task<IEnumerable<TransactionDto>> QueryAsync(TransactionQueryDto query)
        {
            var q = _db.Transactions.AsQueryable();

            if (query.Type.HasValue)
                q = q.Where(t => t.Type == query.Type.Value);
            if (query.Status.HasValue)
                q = q.Where(t => t.Status == query.Status.Value);
            if (query.FromDate.HasValue)
                q = q.Where(t => t.Date >= query.FromDate.Value);
            if (query.ToDate.HasValue)
                q = q.Where(t => t.Date <= query.ToDate.Value);

            var list = await q.ToListAsync();
            return list.Select(t => new TransactionDto
            {
                TransactionId = t.TransactionId,
                Amount = t.Amount,
                Type = t.Type,
                Status = t.Status,
                Date = t.Date
            });
        }

        public async Task<bool> ApproveAsync(int transactionId)
        {
            var transaction = await _db.Transactions.FindAsync(transactionId);
            if (transaction == null || transaction.Status != TransactionStatus.Pending)
                return false;

            transaction.Status = TransactionStatus.Approved;
            _db.Transactions.Update(transaction);

            var audit = new AuditLog
            {
                Timestamp = DateTime.UtcNow,
                UserName = "system",
                Action = $"Approved transaction {transactionId}",
                TransactionId = transactionId
            };
            await _db.AuditLogs.AddAsync(audit);

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectAsync(int transactionId)
        {
            var transaction = await _db.Transactions.FindAsync(transactionId);
            if (transaction == null || transaction.Status != TransactionStatus.Pending)
                return false;

            transaction.Status = TransactionStatus.Rejected;
            _db.Transactions.Update(transaction);

            var audit = new AuditLog
            {
                Timestamp = DateTime.UtcNow,
                UserName = "system",
                Action = $"Rejected transaction {transactionId}",
                TransactionId = transactionId
            };
            await _db.AuditLogs.AddAsync(audit);

            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<TransactionDto> CreateTransferAsync(CreateTransferDto dto)
        {
            using var tx = await _db.Database.BeginTransactionAsync();

            // Debit source
            var sourceAccount = await _db.BankAccounts.FindAsync(dto.SourceBankAccountId);
            var targetAccount = await _db.BankAccounts.FindAsync(dto.TargetBankAccountId);

            if (sourceAccount == null || targetAccount == null)
                throw new Exception("Source or target account not found.");

            if (sourceAccount.Balance < dto.Amount)
                throw new Exception("Insufficient funds.");

            sourceAccount.Balance -= dto.Amount;
            targetAccount.Balance += dto.Amount;

            _db.BankAccounts.Update(sourceAccount);
            _db.BankAccounts.Update(targetAccount);

            var transaction = new Transaction
            {
                Date = dto.Date,
                Amount = dto.Amount,
                Type = TransactionType.Transfer,
                Status = TransactionStatus.Pending,
                BankAccountId = dto.SourceBankAccountId,
                CurrencyId = dto.CurrencyId,
                CounterpartyId = dto.CounterpartyId
            };
            await _db.Transactions.AddAsync(transaction);

            var audit = new AuditLog
            {
                Timestamp = DateTime.UtcNow,
                UserName = dto.CreatedBy,
                Action = $"Transfer {dto.Amount} from {dto.SourceBankAccountId} to {dto.TargetBankAccountId}",
                Transaction = transaction
            };
            await _db.AuditLogs.AddAsync(audit);

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return new TransactionDto
            {
                TransactionId = transaction.TransactionId,
                Amount = transaction.Amount,
                Type = transaction.Type,
                Status = transaction.Status,
                Date = transaction.Date
            };
        }
    }
}
