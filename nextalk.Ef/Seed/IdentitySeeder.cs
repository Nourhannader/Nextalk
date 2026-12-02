using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Authorization.System;
using nextalk.Core.Models;
using Microsoft.AspNetCore.Identity;

namespace nextalk.Ef.Seed
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync( RoleManager<ApplicationRole> roleManager)
        {
            var roles = new[]
            {
            SystemRoles.User,
            SystemRoles.Admin,
            SystemRoles.SuperAdmin
            };

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var role = new ApplicationRole
                    {
                        Id = Guid.NewGuid(),
                        Name = roleName,
                        NormalizedName = roleName.ToUpperInvariant()
                    };

                    var result = await roleManager.CreateAsync(role);

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Failed to create role {roleName}: " +
                            string.Join(", ", result.Errors.Select(e => e.Description)));
                    }
                }
            }
        }
    }
}