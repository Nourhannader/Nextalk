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
    public sealed class MemberJoinedByInviteNotificationHandler(INotificationService notificationService) : IEventHandler<MemberJoinedByInviteEvent>
    {
        public async Task HandleAsync(MemberJoinedByInviteEvent @event, CancellationToken cancellationToken = default)
        {
            if (@event.InvitedByUserId == @event.UserId)
                return;

            await notificationService.SendAsync(
                @event.InvitedByUserId,
                NotificationType.MemberAdded,
                "Member joined",
                "A user joined your group using an invite.",
                new NotificationOptions
                {
                    ConversationId = @event.ConversationId
                });
        }
    }
}
