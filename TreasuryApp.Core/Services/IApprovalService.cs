using System.Threading.Tasks;

namespace TreasuryApp.Core.Services
{
    /// <summary>
    /// Service for approval workflow.
    /// </summary>
    public interface IApprovalService
    {
        /// <summary>
        /// Approves an entity by ID.
        /// </summary>
        Task<bool> ApproveAsync(int entityId);

        /// <summary>
        /// Rejects an entity by ID.
        /// </summary>
        Task<bool> RejectAsync(int entityId);
    }
}