using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.Messages;
using nextalk.Core.Events.Messages;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;

namespace nextalk.Ef.Events.Handlers.Messages
{
    public sealed class MessageEditedSignalRHandler(IChatRealtimeService realtimeService): IEventHandler<MessageEditedEvent>
    {
        public async Task HandleAsync( MessageEditedEvent @event, CancellationToken cancellationToken = default)
        {
            var dto = new MessageEditedDto
            {
                MessageId =@event.MessageId,
                Content = @event.Content,
                Version = @event.Version,
                EditedAt =@event.EditedAt
            };

            await realtimeService.SendToConversationAsync(@event.ConversationId, "MessageEdited", dto, cancellationToken);
        }
    }
}
