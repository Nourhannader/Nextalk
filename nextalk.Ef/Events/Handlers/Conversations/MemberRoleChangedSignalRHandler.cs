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
    public sealed class MemberRoleChangedSignalRHandler(IChatRealtimeService realtimeService) : IEventHandler<MemberRoleChangedEvent>
    {
        public async Task HandleAsync(MemberRoleChangedEvent @event, CancellationToken cancellationToken = default)
        {
            var payload = new
            {
                @event.ConversationId,
                @event.UserId,
                @event.OldRole,
                @event.NewRole,
                @event.ChangedByUserId,
                @event.ChangedAt
            };

            await realtimeService.SendToConversationAsync(@event.ConversationId, "MemberRoleChanged", payload, cancellationToken);

            await realtimeService.SendToUserAsync(@event.UserId,"YourRoleChanged",payload,cancellationToken);
        }
    }
}
