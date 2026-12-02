using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Repositories;
using nextalk.Core.Models;
using nextalk.Ef.Data;
using Microsoft.EntityFrameworkCore;

namespace nextalk.Ef.Repositories
{
    public sealed class NotificationPreferenceRepository(ApplicationDbContext context) : INotificationPreferenceRepository
    {
        public async Task AddAsync(NotificationPreferences entity)
        {
            await context.NotificationPreferences
                .AddAsync(entity);
        }


        public async Task<NotificationPreferences?>  GetByUserIdAsync(Guid userId)
        {
            return await context.NotificationPreferences
                .FirstOrDefaultAsync(x =>
                    x.UserId == userId);
        }
    }
}
