using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.BackgroundJobs;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.Services.CleanUp;
using Hangfire;

namespace nextalk.Ef.Jobs
{
    [Queue("maintenance")]
    [AutomaticRetry(Attempts = 3)]
    public sealed class ChatMaintenanceJob(IOutboxCleanupService outboxCleanup, IGroupInviteService inviteService, IOrphanFileCleanupService fileCleanup) : IChatMaintenanceJob
    {

        public Task CleanupProcessedOutboxAsync()
        {
            var cutoff = DateTime.UtcNow.AddDays(-7);

            return outboxCleanup.DeleteProcessedOlderThanAsync(cutoff);
        }

        public Task ExpireInvitesAsync()
        {
            return inviteService.ExpireAllDueInvitesAsync();
        }

        public Task CleanupOrphanedFilesAsync()
        {
            return fileCleanup.CleanupAsync();
        }
    }
}
