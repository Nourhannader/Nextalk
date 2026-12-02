using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Media
{
    public sealed record MediaProcessingFailedEvent(Guid StoredFileId,Guid MessageId, Guid ConversationId,
    string Error, DateTime FailedAt) : DomainEvent;
}
