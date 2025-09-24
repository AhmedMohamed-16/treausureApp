using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TreasuryApp.Data.Identity;
using TreasuryApp.Server.DTOs.Auth;
using TreasuryApp.Server.Services;

namespace TreasuryApp.Server.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ITokenService _tokenService;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new ApplicationUser
            {
                UserName = dto.Username,
                Email = dto.Email,
                FullName = dto.FullName,
                Branch = dto.Branch
            };

            var result = await _userManager.CreateAsync(user, dto.Password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            if (!string.IsNullOrWhiteSpace(dto.Role))
            {
                await _userManager.AddToRoleAsync(user, dto.Role);
            }

            return Ok(new { message = "User registered successfully." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _userManager.FindByNameAsync(dto.Username);
            if (user == null)
                return Unauthorized(new { message = "Invalid credentials." });

            var result = await _signInManager.CheckPasswordSignInAsync(user, dto.Password, false);
            if (!result.Succeeded)
                return Unauthorized(new { message = "Invalid credentials." });

            var roles = await _userManager.GetRolesAsync(user);
            var token = _tokenService.CreateToken(user, roles);

            var expiryMinutes = int.TryParse(HttpContext.RequestServices
                .GetService(typeof(Microsoft.Extensions.Configuration.IConfiguration))?
                .GetType()
                .GetProperty("Item")?
                .GetValue(HttpContext.RequestServices.GetService(typeof(Microsoft.Extensions.Configuration.IConfiguration)), new object[] { "Jwt:TokenLifetimeMinutes" })?.ToString(), out var minutes)
                ? minutes : 60;

            var response = new LoginResponseDto
            {
                Token = token,
                Roles = roles.ToList(),
                ExpiresIn = expiryMinutes * 60,
                Username = user.UserName,
                FullName = user.FullName,
                Branch = user.Branch
            };

            return Ok(response);
        }
    }
}