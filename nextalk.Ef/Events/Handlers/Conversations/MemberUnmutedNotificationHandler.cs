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
    public sealed class MemberUnmutedNotificationHandler(INotificationService notificationService): IEventHandler<MemberUnmutedEvent>
    {
        public Task HandleAsync(MemberUnmutedEvent @event, CancellationToken cancellationToken = default)
        {
            return notificationService.SendAsync(
                @event.UserId,
                NotificationType.MemberUnmuted,
                "Mute removed",
                "Your group mute has been removed.",
                new NotificationOptions
                {
                    ConversationId = @event.ConversationId
                });
        }
    }
}
