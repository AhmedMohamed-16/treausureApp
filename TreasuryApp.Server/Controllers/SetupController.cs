using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TreasuryApp.Server.Services;

namespace TreasuryApp.Server.Controllers
{
    [ApiController]
    [Route("api/setup")]
    public class SetupController : ControllerBase
    {
        private readonly RolesSeeder _rolesSeeder;

        public SetupController(RolesSeeder rolesSeeder)
        {
            _rolesSeeder = rolesSeeder;
        }

        [HttpPost("seed-roles")]
        public async Task<IActionResult> SeedRoles()
        {
            await _rolesSeeder.SeedAsync();
            return Ok(new { message = "Roles and demo admin user seeded." });
        }
    }
}
