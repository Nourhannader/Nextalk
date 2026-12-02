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
    public sealed class MemberUnbannedSignalRHandler(IChatRealtimeService realtimeService) : IEventHandler<MemberUnbannedEvent>
    {
        public async Task HandleAsync( MemberUnbannedEvent @event, CancellationToken cancellationToken = default)
        {
            var payload = new
            {
                @event.ConversationId,
                @event.UserId,
                @event.UnbannedByUserId,
                @event.UnbannedAt
            };

            await realtimeService.SendToUserAsync( @event.UserId, "UnbannedFromGroup", payload, cancellationToken);
        }
    }
}
