using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Media
{
    public sealed record MediaProcessedEvent(Guid MessageId,Guid ConversationId, Guid StoredFileId,
    int? Width, int? Height, double? DurationSeconds,Guid? ThumbnailFileId, DateTime ProcessedAt ) : DomainEvent;
}
