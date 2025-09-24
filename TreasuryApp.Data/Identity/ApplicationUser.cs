using Microsoft.AspNetCore.Identity;

namespace TreasuryApp.Data.Identity
{
    /// <summary>
    /// Application user with additional properties.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        /// <summary>
        /// Full name of the user.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Branch name or code.
        /// </summary>
        public string Branch { get; set; }
    }
}
