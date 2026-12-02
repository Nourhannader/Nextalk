using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Interfaces.Repositories;
using nextalk.Core.Models;
using nextalk.Ef.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace nextalk.Ef.Repositories
{
    public class AuthRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager) : IAuthRepository
    {
        
        //user
        public async Task<ApplicationUser?> GetByEmailAsync(string email)
        {
            return await userManager.FindByEmailAsync(email);
        }
        public async Task<ApplicationUser?> GetByIdAsync(Guid userId)
        {
            return await userManager.FindByIdAsync(userId.ToString());
        }

        public async Task<ApplicationUser?> GetByNameAsync(string username)
        {
            return await userManager.FindByNameAsync(username);
        }
        public async Task<ApplicationUser?>GetByIdWithProfileImageAsync(Guid userId)
        {
            return await context.Users
                .Include(x => x.ProfileImage)
                .FirstOrDefaultAsync(x => x.Id == userId);
        }
        public async Task<IdentityResult> CreateUserAsync(ApplicationUser user, string password)
        {
            return await userManager.CreateAsync(user, password);
        }
        public async Task<IdentityResult> AddToRoleAsync(ApplicationUser user, SystemRole role)
        {
            return await userManager.AddToRoleAsync(user, role.ToString());
        }
        public async Task<IdentityResult> updateState(ApplicationUser user)
        {
           return await userManager.UpdateAsync(user);
        }
        public async Task<bool> UsernameExistsAsync(string username,Guid currentUserId)
        {
            return await context.Users
                .AnyAsync(x =>
                    x.UserName == username &&
                    x.Id != currentUserId);
        }
        public async Task<bool> CheckPasswordAsync(ApplicationUser user, string password)
        {
            return await userManager.CheckPasswordAsync(user, password);
        }
        

    }
}
