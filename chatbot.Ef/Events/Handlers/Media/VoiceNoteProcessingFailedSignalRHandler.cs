using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using chatbot.Core.Enums;
using chatbot.Core.Events.Media;
using chatbot.Core.Interfaces.Events;
using chatbot.Core.Interfaces.Services;

namespace chatbot.Ef.Events.Handlers.Media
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
