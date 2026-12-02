using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Events.Conversations;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Repositories;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.UnitOFWork;

namespace nextalk.Ef.Events.Handlers.Conversations
{
    public sealed class ConversationCreatedSignalRHandler(IUnitOfWork unitOfWork, IChatRealtimeService realtimeService) : IEventHandler<ConversationCreatedEvent>
    {
        public async Task HandleAsync(ConversationCreatedEvent @event, CancellationToken cancellationToken = default)
        {
            var memberIds = await unitOfWork.ConversationMember
             .GetActiveMemberIdsAsync(@event.ConversationId);

            foreach (var userId in memberIds)
            {
                await realtimeService.SendToUserAsync(
                    userId,
                    "ConversationCreated",
                    new
                    {
                        @event.ConversationId,
                        @event.CreatedByUserId,
                        @event.ConversationType,
                        @event.CreatedAt
                    },
                    cancellationToken);
            }
        }
    }
}
