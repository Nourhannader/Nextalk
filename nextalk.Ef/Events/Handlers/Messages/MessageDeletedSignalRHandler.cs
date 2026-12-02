using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.Messages;
using nextalk.Core.Enums;
using nextalk.Core.Events.Messages;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;
using MimeKit;

namespace nextalk.Ef.Events.Handlers.Messages
{
    public sealed class MessageDeletedSignalRHandler(IChatRealtimeService realtimeService) : IEventHandler<MessageDeletedEvent>
    {
        public async Task HandleAsync(MessageDeletedEvent @event, CancellationToken cancellationToken = default)
        {
            if (@event.DeleteType == MessageDeleteType.ForEveryone)
            {
                var dto = new DeleteMessageResultDto
                {
                    MessageId = @event.MessageId,
                    ConversationId = @event.ConversationId,
                    DeletedByUserId = @event.UserId,
                    DeletedAt = @event.DeletedAt
                };

                await realtimeService.SendToConversationAsync(@event.ConversationId, "MessageDeleted", dto, cancellationToken);

                return;
            }

            var userDto = new MessageDeletedForUserDto
            {
                MessageId = @event.MessageId,
                ConversationId = @event.ConversationId,
                DeletedAt = @event.DeletedAt
            };

            await realtimeService.SendToUserAsync(@event.UserId, "MessageDeletedForUser", userDto, cancellationToken);
        }
    }
}
