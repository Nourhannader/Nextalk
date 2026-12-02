using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Messages
{
    public sealed record MessageForwardedEvent(Guid MessageId, Guid OriginalMessageId,
       Guid SourceConversationId, Guid TargetConversationId, Guid ForwardedByUserId, DateTime ForwardedAt) : DomainEvent;
}
