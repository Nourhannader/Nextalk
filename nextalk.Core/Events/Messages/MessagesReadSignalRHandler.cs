using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.MessageStatus;
using nextalk.Core.Events.Messages;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;

namespace nextalk.Ef.Events.Handlers.Messages
{
    public sealed class MessagesReadSignalRHandler(IChatRealtimeService realtimeService) : IEventHandler<MessagesReadEvent>
    {
        public async Task HandleAsync(MessagesReadEvent @event, CancellationToken cancellationToken = default)
        {
            var dto = new MessagesReadEventDto
            {
                UserId = @event.UserId,
                ConversationId = @event.ConversationId,
                LastMessageId = @event.LastMessageId,
                ReadAt = @event.ReadAt
            };

            await realtimeService.SendToConversationAsync(@event.ConversationId,"MessageRead" ,dto);
        }
    }
}
