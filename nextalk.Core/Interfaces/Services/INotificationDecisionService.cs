using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Services
{
    public interface INotificationDecisionService
    {
        Task<NotificationOptions> GetOptionsAsync(Guid userId, NotificationType type, Guid? conversationId = null, Guid? messageId = null);
    }
}
