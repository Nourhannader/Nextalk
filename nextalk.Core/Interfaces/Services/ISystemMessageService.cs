using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Services
{
    public interface ISystemMessageService
    {
        Task<Message> CreateAsync(Guid conversationId,SystemMessageType type,
        Guid? actorId = null,
        Guid? targetUserId = null);
    }
}
