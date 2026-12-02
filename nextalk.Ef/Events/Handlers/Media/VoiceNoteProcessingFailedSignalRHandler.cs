using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Events.Media;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;

namespace nextalk.Ef.Events.Handlers.Media
{
    public class VoiceNoteProcessingFailedSignalRHandler(IChatRealtimeService realtimeService) : IEventHandler<VoiceNoteProcessingFailedEvent>
    {
        public Task HandleAsync(VoiceNoteProcessingFailedEvent @event, CancellationToken cancellationToken)
        {
            var payload = new
            {
                @event.MessageId,
                @event.VoiceNoteId,
                Status = FileProcessingStatus.Failed.ToString(),
                @event.Error,
                @event.FailedAt
            };

            return realtimeService.SendToConversationAsync(@event.ConversationId, "VoiceNoteProcessingFailed", payload, cancellationToken);
        }
    }
}
