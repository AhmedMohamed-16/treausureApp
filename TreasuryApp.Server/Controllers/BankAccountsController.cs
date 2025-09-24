using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TreasuryApp.Core.Services;
using TreasuryApp.Core.DTOs;

namespace TreasuryApp.Server.Controllers
{
    [ApiController]
    [Route("api/bankaccounts")]
    [Authorize]
    public class BankAccountsController : ControllerBase
    {
        private readonly IBankAccountService _bankAccountService;

        public BankAccountsController(IBankAccountService bankAccountService)
        {
            _bankAccountService = bankAccountService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var accounts = await _bankAccountService.GetAllAsync();
            return Ok(accounts);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var account = await _bankAccountService.GetByIdAsync(id);
            if (account == null) return NotFound();
            return Ok(account);
        }

        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Create([FromBody] CreateBankAccountDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var account = await _bankAccountService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = account.BankAccountId }, account);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateBankAccountDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var updated = await _bankAccountService.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _bankAccountService.DeleteAsync(id);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}