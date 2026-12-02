using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nextalk.Core.Interfaces.Services.CleanUp
{
    public interface INotificationCleanupService
    {
        Task CleanupOldNotificationsAsync(DateTime cutoffDate);
    }
}
