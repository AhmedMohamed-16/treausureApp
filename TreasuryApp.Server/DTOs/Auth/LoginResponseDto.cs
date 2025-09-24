using System.Collections.Generic;

namespace TreasuryApp.Server.DTOs.Auth
{
    public class LoginResponseDto
    {
        public string Token { get; set; }
        public List<string> Roles { get; set; }
        public int ExpiresIn { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Branch { get; set; }
    }
}