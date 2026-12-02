using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Messages
{
    public sealed record MessageCreatedEvent(Guid MessageId,
        Guid ConversationId,
        Guid SenderId,
        string? Content,
        MessageType MessageType,
        Guid? ReplyToMessageId,
        DateTime SentAt
        ) : DomainEvent;
    
}
