using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Events.Conversations;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;

namespace nextalk.Ef.Events.Handlers.Conversations
{
    public sealed class ConversationReadSignalRHandler(IChatRealtimeService realtimeService) : IEventHandler<ConversationReadEvent>
    {
        public async Task HandleAsync(ConversationReadEvent @event, CancellationToken cancellationToken = default)
        {
            var payload = new
            {
                @event.UserId,
                @event.ReadAt
            };
            await realtimeService.SendToConversationAsync( @event.ConversationId,"ConversationRead",payload);
        }
    }
}
