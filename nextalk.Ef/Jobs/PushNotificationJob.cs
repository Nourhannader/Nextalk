using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Interfaces.BackgroundJobs;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Models;
using Hangfire;
using Microsoft.Extensions.Logging;

namespace nextalk.Ef.Jobs
{
    [Queue("notifications")]
    [AutomaticRetry(Attempts = 5)]
    public sealed class PushNotificationJob(INotificationService notificationService, ILogger<PushNotificationJob> logger) : IPushNotificationJob
    {
        public async Task SendAsync(Guid userId, NotificationType type, string title, string body, NotificationOptions? options = null)
        {
            logger.LogInformation("Sending notification {title}", title);

            await notificationService.SendAsync(userId, type, title, body, options);

            logger.LogInformation("Notification {title} sent", title);
        }
    }
}
