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
    public sealed class MemberUnbannedNotificationHandler( INotificationService notificationService): IEventHandler<MemberUnbannedEvent>
    {
        public Task HandleAsync(MemberUnbannedEvent @event, CancellationToken cancellationToken = default)
        {
            return notificationService.SendAsync( @event.UserId, NotificationType.MemberUnbanned,
                "Ban removed","Your group ban has been removed. You can be added to the group again.",
                new NotificationOptions { ConversationId = @event.ConversationId });
        }
    }
}
