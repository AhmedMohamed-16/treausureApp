using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TreasuryApp.Data;

namespace TreasuryApp.Server.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly TreasuryDbContext _db;
        public DashboardController(TreasuryDbContext db)
        {
            _db = db;
        }

        // GET /api/dashboard/balances
        [HttpGet("balances")]
        public async Task<IActionResult> GetBalances()
        {
            var safeBalances = await _db.Safes
                .GroupBy(s => new { s.CurrencyId, s.Name })
                .Select(g => new TreasuryApp.Core.DTOs.BalanceItemDto {
                    Type = "Safe",
                    Name = g.Key.Name,
                    CurrencyId = g.Key.CurrencyId,
                    Balance = g.Sum(s => s.Balance)
                }).ToListAsync();

            var bankBalances = await _db.BankAccounts
                .GroupBy(b => new { b.CurrencyId, b.BankName })
                .Select(g => new TreasuryApp.Core.DTOs.BalanceItemDto {
                    Type = "Bank",
                    Name = g.Key.BankName,
                    CurrencyId = g.Key.CurrencyId,
                    Balance = g.Sum(b => b.Balance)
                }).ToListAsync();

            var result = safeBalances.Concat(bankBalances);
            return Ok(result);
        }

        // GET /api/dashboard/cashflow?days=30
        [HttpGet("cashflow")]
        public async Task<IActionResult> GetCashflow([FromQuery] int days = 30)
        {
            var fromDate = DateTime.Today.AddDays(-days);
            var cashflow = await _db.Transactions
                .Where(t => t.Date >= fromDate)
                .GroupBy(t => t.Date.Date)
                .Select(g => new TreasuryApp.Core.DTOs.CashflowItemDto {
                    Date = g.Key,
                    Inflow = g.Where(t => t.Amount > 0).Sum(t => t.Amount),
                    Outflow = g.Where(t => t.Amount < 0).Sum(t => t.Amount)
                })
                .OrderBy(x => x.Date)
                .ToListAsync();
            return Ok(cashflow);
        }
    }
}
