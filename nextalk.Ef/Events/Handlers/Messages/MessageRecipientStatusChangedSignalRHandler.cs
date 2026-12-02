using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.MessageStatus;
using nextalk.Core.Events.Messages;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.UnitOFWork;

namespace nextalk.Ef.Events.Handlers.Messages
{
    public sealed class MessageRecipientStatusChangedSignalRHandler(IUnitOfWork unitOfWork,IChatRealtimeService realtimeService) : IEventHandler<MessageRecipientStatusChangedEvent>
    {
        public async Task HandleAsync( MessageRecipientStatusChangedEvent @event, CancellationToken cancellationToken = default)
        {
            var recipient = await unitOfWork.MessageStatuses.GetAsync(@event.MessageId, @event.UserId);

            if (recipient is null)
                return;

            var dto = new MessageRecipientStatusDto
            {
                MessageId = recipient.MessageId,
                UserId = recipient.RecipientId,
                UserName = recipient.Recipient?.UserName ?? string.Empty,
                Status = recipient.Status,
                SentAt = recipient.SentAt,
                DeliveredAt = recipient.DeliveredAt,
                ReadAt = recipient.ReadAt
            };

            await realtimeService.SendToConversationAsync(@event.ConversationId, "MessageStatusChanged", dto, cancellationToken);
        }
    }
}
