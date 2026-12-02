using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.BackgroundJobs;
using nextalk.Core.Interfaces.Services.CleanUp;
using nextalk.Core.Interfaces.UnitOFWork;
using nextalk.Ef.Data;
using nextalk.Ef.UnitOfWork;
using Hangfire;
using Microsoft.Extensions.Logging;

namespace nextalk.Ef.Jobs
{
    [Queue("maintenance")]
    [AutomaticRetry(Attempts = 3)]
    public sealed class NotificationCleanupJob(INotificationCleanupService cleanupService) : INotificationCleanupJob
    {

        public Task CleanupAsync()
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-90);

            return cleanupService.CleanupOldNotificationsAsync(cutoffDate);
        }
    }
}
