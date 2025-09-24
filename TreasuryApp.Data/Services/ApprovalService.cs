using System.Threading.Tasks;
using TreasuryApp.Core.Services;
using TreasuryApp.Data;
using TreasuryApp.Core.Models;
using TreasuryApp.Core.Models; // Added using directive for TransactionStatus

namespace TreasuryApp.Data.Services
{
    public class ApprovalService : IApprovalService
    {
        private readonly TreasuryDbContext _db;

        public ApprovalService(TreasuryDbContext db)
        {
            _db = db;
        }

        public async Task<bool> ApproveAsync(int entityId)
        {
            // Example: Approve a transaction
            var transaction = await _db.Transactions.FindAsync(entityId);
            if (transaction == null || transaction.Status != TransactionStatus.Pending)
                return false;
            transaction.Status = TransactionStatus.Approved;
            _db.Transactions.Update(transaction);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectAsync(int entityId)
        {
            var transaction = await _db.Transactions.FindAsync(entityId);
            if (transaction == null || transaction.Status != TransactionStatus.Pending)
                return false;
            transaction.Status = TransactionStatus.Rejected;
            _db.Transactions.Update(transaction);
            await _db.SaveChangesAsync();
            return true;
        }
    }
}