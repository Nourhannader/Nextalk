using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Events.Media;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.UnitOFWork;
using Microsoft.Extensions.Logging;

namespace nextalk.Ef.Events.Handlers.Media
{
    public sealed class MediaProcessingFailedSignalRHandler( IChatRealtimeService realtimeService) : IEventHandler<MediaProcessingFailedEvent>
    {
        public Task HandleAsync( MediaProcessingFailedEvent @event, CancellationToken cancellationToken = default)
        {
            var payload = new
            {
                @event.MessageId,
                @event.StoredFileId,
                Status = FileProcessingStatus.Failed.ToString(),
                @event.Error,
                @event.FailedAt
            };

            return realtimeService.SendToConversationAsync(@event.ConversationId,"MediaProcessingFailed",payload,cancellationToken);
        }
    }
}
