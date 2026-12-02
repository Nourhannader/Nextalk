using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.BackgroundJobs
{
    public interface IPushNotificationJob
    {
        Task SendAsync(Guid userId, NotificationType type, string title, string body, NotificationOptions? options = null);
    }
}
