using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.BackgroundJobs;
using nextalk.Core.Interfaces.Services.CleanUp;
using nextalk.Core.Interfaces.UnitOFWork;
using Microsoft.Extensions.Logging;
using ServiceStack;

namespace nextalk.Ef.Jobs
{
    public class SessionCleanupJob(ISessionCleanupService sessionCleanup) : ISessionCleanupJob
    {
        public Task CleanupAsync()
        {
            var cutoffDate = DateTime.UtcNow.AddDays(-30);

            return sessionCleanup.CleanupExpiredSessionsAsync( cutoffDate);
        }
    }
}
