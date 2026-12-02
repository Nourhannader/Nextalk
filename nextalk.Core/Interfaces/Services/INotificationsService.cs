using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.DTOs.Notifications;
using nextalk.Core.Enums;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Services
{
    public interface INotificationService
    {
        Task SendAsync( Guid userId,NotificationType type,string title, string body,NotificationOptions? options = null);

        Task<PagedResultDto<NotificationDto>> GetAsync(Guid userId,int pageNumber,int pageSize);

        Task MarkAsReadAsync(Guid userId,Guid notificationId);

        Task MarkAllAsReadAsync(Guid userId);

        Task<int> GetUnreadCountAsync( Guid userId);
        
    }
}
