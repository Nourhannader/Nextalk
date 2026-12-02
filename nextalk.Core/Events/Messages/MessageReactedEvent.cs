using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Messages
{
    public sealed record MessageReactedEvent(Guid MessageId, Guid ConversationId,
       Guid UserId, ReactionType ReactionType, bool IsRemoved, DateTime ReactedAt) : DomainEvent;
    
}
