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
    public sealed class MessageReplyNotificationHandler(INotificationService notificationService,IUnitOfWork unitOfWork): IEventHandler<MessageCreatedEvent>
    {
        public async Task HandleAsync( MessageCreatedEvent @event, CancellationToken cancellationToken = default)
        {
            if (!@event.ReplyToMessageId.HasValue)
                return;

            var original =await unitOfWork.Messages.GetByIdAsync(@event.ReplyToMessageId.Value);

            if (original is null)
                return;

            if (original.SenderId == @event.SenderId)
                return;

            await notificationService.SendAsync( original.SenderId, NotificationType.MessageReply, "New reply","Someone replied to your message.",
            new NotificationOptions
            {
                ConversationId = @event.ConversationId,
                MessageId =@event.MessageId
            });
        }
    }
}
