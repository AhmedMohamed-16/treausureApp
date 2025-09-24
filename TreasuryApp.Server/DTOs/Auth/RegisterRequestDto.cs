using System.ComponentModel.DataAnnotations;

namespace TreasuryApp.Server.DTOs.Auth
{
    public class RegisterRequestDto
    {
        [Required]
        [MinLength(3)]
        public string Username { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        public string FullName { get; set; }
        public string Branch { get; set; }
        public string Role { get; set; }
    }
}