using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Events.Notifications;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;

namespace nextalk.Ef.Events.Handlers.Notifications
{
    public sealed class NotificationCreatedSignalRHandler(
    IChatRealtimeService realtimeService)
    : IEventHandler<NotificationCreatedEvent>
    {
        public async Task HandleAsync( NotificationCreatedEvent @event, CancellationToken cancellationToken = default)
        {
            if (!@event.SendRealtime)
                return;

            var dto = new
            {
                @event.NotificationId,
                @event.Type,
                @event.Title,
                @event.Body,
                @event.ConversationId,
                @event.MessageId,
                @event.Data,
                @event.CreatedAt,
                @event.SoundEnabled
            };

            await realtimeService.SendToUserAsync(@event.UserId, "NotificationCreated", dto, cancellationToken);
        }
    }
}
