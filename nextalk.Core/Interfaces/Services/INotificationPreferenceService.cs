using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.Notifications;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Services
{
    public interface INotificationPreferenceService
    {
        Task<NotificationPreferencesDto> GetAsync(Guid userId);

        Task UpdateAsync(Guid userId,UpdateNotificationPreferencesDto dto);
    }
}
