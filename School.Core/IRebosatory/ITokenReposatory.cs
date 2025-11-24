using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using School.Core.Models;

namespace School.Core.IRebosatory
{
    public interface ITokenReposatory
    {
        Task<string> GenerateJwtToken(ApplicationUser user, UserManager<ApplicationUser> userManager);
        RefreshToken GenerateRefreshToken();
        Task<bool> RevokeRefreshTokenAsync(string token, UserManager<ApplicationUser> userManager);
    }
}
