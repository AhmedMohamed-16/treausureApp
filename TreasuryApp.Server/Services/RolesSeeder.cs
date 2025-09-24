using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using TreasuryApp.Data.Identity;

namespace TreasuryApp.Server.Services
{
    /// <summary>
    /// Service to seed roles and demo admin user.
    /// </summary>
    public class RolesSeeder
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public RolesSeeder(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager)
        {
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public async Task SeedAsync()
        {
            string[] roles = { "Treasurer", "Accountant", "Manager" };
            foreach (var role in roles)
            {
                if (!await _roleManager.RoleExistsAsync(role))
                    await _roleManager.CreateAsync(new IdentityRole(role));
            }

            var adminUser = await _userManager.FindByNameAsync("admin");
            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = "admin@demo.com",
                    FullName = "Demo Admin",
                    Branch = "HQ"
                };
                await _userManager.CreateAsync(adminUser, "Admin@123");
                await _userManager.AddToRoleAsync(adminUser, "Manager");
            }
        }
    }
}