using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TreasuryApp.Core.Services;

namespace TreasuryApp.Server.Controllers
{
    [ApiController]
    [Route("api/approval")]
    [Authorize(Roles = "Manager")]
    public class ApprovalController : ControllerBase
    {
        private readonly IApprovalService _approvalService;

        public ApprovalController(IApprovalService approvalService)
        {
            _approvalService = approvalService;
        }

        [HttpPost("{id:int}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            var success = await _approvalService.ApproveAsync(id);
            if (!success) return BadRequest(new { message = "Cannot approve entity." });
            return Ok(new { message = "Entity approved." });
        }

        [HttpPost("{id:int}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var success = await _approvalService.RejectAsync(id);
            if (!success) return BadRequest(new { message = "Cannot reject entity." });
            return Ok(new { message = "Entity rejected." });
        }
    }
}