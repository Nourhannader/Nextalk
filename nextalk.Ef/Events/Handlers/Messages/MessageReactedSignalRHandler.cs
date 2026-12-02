using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.Reactions;
using nextalk.Core.Events.Messages;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;

namespace nextalk.Ef.Events.Handlers.Messages
{
    public sealed class MessageReactedSignalRHandler( IChatRealtimeService realtimeService): IEventHandler<MessageReactedEvent>
    {
        public async Task HandleAsync( MessageReactedEvent @event, CancellationToken cancellationToken = default)
        {
            var dto = new ReactionResultDto
            {
                MessageId = @event.MessageId,
                ConversationId = @event.ConversationId,
                UserId = @event.UserId,
                ReactionType = @event.ReactionType,
                IsRemoved = @event.IsRemoved,
                ReactedAt = @event.ReactedAt
            };

            await realtimeService.SendToConversationAsync(@event.ConversationId, "MessageReactionChanged", dto, cancellationToken);
        }
    }
}
