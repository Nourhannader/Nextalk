using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Messages
{
    public sealed record MessageReplyCreatedEvent(Guid MessageId, Guid ReplyToMessageId ,
            Guid ConversationId , Guid SenderId, Guid OriginalMessageSenderId , string? Content , DateTime SentAt ):DomainEvent;
    
}
