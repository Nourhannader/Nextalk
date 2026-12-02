using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Events.Conversations;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Models;

namespace nextalk.Ef.Events.Handlers.Conversations
{
    public sealed class MemberMutedNotificationHandler(INotificationService notificationService) : IEventHandler<MemberMutedEvent>
    {
        public Task HandleAsync( MemberMutedEvent @event,CancellationToken cancellationToken = default)
        {
            return notificationService.SendAsync(@event.UserId, NotificationType.MemberMuted, "You were muted",
                @event.MutedUntil.HasValue
                    ? $"You have been muted until {@event.MutedUntil.Value:u}."
                    : "You have been muted by a group admin.",
                new NotificationOptions
                {
                    ConversationId = @event.ConversationId
                });
        }
    }
}
