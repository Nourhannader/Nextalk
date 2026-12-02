using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Events;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Messages
{
    public sealed record MessageEditedEvent(Guid MessageId, Guid ConversationId,
        Guid UserId,string Content, int Version,DateTime EditedAt) : DomainEvent;
    
}
