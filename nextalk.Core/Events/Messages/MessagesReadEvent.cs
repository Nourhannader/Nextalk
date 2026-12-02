using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Messages
{
    public sealed record MessagesReadEvent(Guid ConversationId,Guid UserId,
    Guid LastMessageId, DateTime ReadAt) : DomainEvent;
}
