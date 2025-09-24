using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TreasuryApp.Core.Services;
using TreasuryApp.Core.DTOs;
using TreasuryApp.Core.Models;

namespace TreasuryApp.Server.Controllers
{
    [ApiController]
    [Route("api/transactions")]
    [Authorize]
    public class TransactionsController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionsController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        // GET /api/transactions?fromDate=...&toDate=...&currencyId=...&type=...&status=...&page=...&pageSize=...
        [HttpGet]
        public async Task<ActionResult<PagedResultDto<TransactionDto>>> GetTransactions(
            [FromQuery] DateTime? fromDate,
            [FromQuery] DateTime? toDate,
            [FromQuery] int? currencyId,
            [FromQuery] TransactionType? type,
            [FromQuery] TransactionStatus? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var query = new TransactionQueryDto
            {
                FromDate = fromDate,
                ToDate = toDate,
                CurrencyId = currencyId,
                Type = type,
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var result = await _transactionService.QueryAsync(query);
            return Ok(result);
        }

        // GET /api/transactions/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TransactionDto>> GetTransaction(int id)
        {
            var transaction = await _transactionService.GetByIdAsync(id);
            if (transaction == null)
                return NotFound();
            return Ok(transaction);
        }

        // POST /api/transactions
        [HttpPost]
        [Authorize(Roles = "Treasurer,Accountant")]
        public async Task<ActionResult<TransactionDto>> CreateTransaction([FromBody] CreateTransactionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _transactionService.CreateTransactionAsync(dto);
            return CreatedAtAction(nameof(GetTransaction), new { id = result.TransactionId }, result);
        }

        // PUT /api/transactions/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "Treasurer,Accountant")]
        public async Task<ActionResult<TransactionDto>> UpdateTransaction(int id, [FromBody] UpdateTransactionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var transaction = await _transactionService.GetByIdAsync(id);
            if (transaction == null)
                return NotFound();

            // Implement update logic in service if needed
            // For now, return NotImplemented
            return StatusCode(501, "Update not implemented.");
        }

        // POST /api/transactions/{id}/approve
        [HttpPost("{id:int}/approve")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> ApproveTransaction(int id)
        {
            var success = await _transactionService.ApproveAsync(id);
            if (!success)
                return BadRequest(new { message = "Cannot approve transaction." });
            return Ok(new { message = "Transaction approved." });
        }

        // POST /api/transactions/{id}/reject
        [HttpPost("{id:int}/reject")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> RejectTransaction(int id)
        {
            var success = await _transactionService.RejectAsync(id);
            if (!success)
                return BadRequest(new { message = "Cannot reject transaction." });
            return Ok(new { message = "Transaction rejected." });
        }
    }
}