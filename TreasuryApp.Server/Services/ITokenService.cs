using System.Collections.Generic;
using TreasuryApp.Data.Identity;

namespace TreasuryApp.Server.Services
{
    /// <summary>
    /// Service for creating JWT tokens for users.
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Creates a signed JWT token for the specified user and roles.
        /// </summary>
        /// <param name="user">The application user.</param>
        /// <param name="roles">The roles assigned to the user.</param>
        /// <returns>JWT token as string.</returns>
        string CreateToken(ApplicationUser user, IList<string> roles);
    }
}