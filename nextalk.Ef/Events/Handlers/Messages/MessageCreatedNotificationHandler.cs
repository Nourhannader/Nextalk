using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Events.Messages;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.UnitOFWork;
using nextalk.Core.Models;

namespace nextalk.Ef.Events.Handlers.Messages
{
    public sealed class MessageCreatedNotificationHandler(INotificationService notificationService,IUnitOfWork unitOfWork) : IEventHandler<MessageCreatedEvent>
    {
        public async Task HandleAsync( MessageCreatedEvent @event, CancellationToken cancellationToken = default)
        {
            var recipientIds =await unitOfWork.ConversationMember.GetOtherMemberIdsAsync( @event.ConversationId,@event.SenderId);

            foreach (var recipientId in recipientIds)
            {
                await notificationService.SendAsync( recipientId, NotificationType.NewMessage,"New message",
                    @event.Content ?? "New message",
                    new NotificationOptions
                    {
                        ConversationId = @event.ConversationId,
                        MessageId = @event.MessageId
                    });
            }
        }
    }
}
