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
    public sealed class MemberAddedNotificationHandler( INotificationService notificationService) : IEventHandler<MemberAddedEvent>
    {
        public async Task HandleAsync(MemberAddedEvent @event,CancellationToken cancellationToken = default)
        {
            await notificationService.SendAsync(
            @event.UserId,
            NotificationType.MemberAdded,
            "Added to group",
            "You have been added to a group.",
            new NotificationOptions
            {
                ConversationId = @event.ConversationId
            });
        }
    }
}
