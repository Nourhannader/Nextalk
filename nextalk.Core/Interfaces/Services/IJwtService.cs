using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;
using System.IdentityModel.Tokens.Jwt;

namespace nextalk.Core.Interfaces.Services
{
    public interface IJwtService
    {
        Task<string> GenerateAccessTokenAsync(ApplicationUser user); 
       string GenerateRefreshToken();
    }
}
