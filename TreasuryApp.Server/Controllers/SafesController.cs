using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TreasuryApp.Core.Services;
using TreasuryApp.Core.DTOs;

namespace TreasuryApp.Server.Controllers
{
    [ApiController]
    [Route("api/safes")]
    [Authorize]
    public class SafesController : ControllerBase
    {
        private readonly ISafeService _safeService;

        public SafesController(ISafeService safeService)
        {
            _safeService = safeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var safes = await _safeService.GetAllAsync();
            return Ok(safes);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var safe = await _safeService.GetByIdAsync(id);
            if (safe == null) return NotFound();
            return Ok(safe);
        }

        [HttpPost]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> Create([FromBody] CreateSafeDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var safe = await _safeService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = safe.SafeId }, safe);
        }
    }
}