using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Repositories
{
    public interface INotificationPreferenceRepository
    { 
       Task AddAsync(NotificationPreferences entity);
        Task<NotificationPreferences?> GetByUserIdAsync(Guid userId);
    }
}
