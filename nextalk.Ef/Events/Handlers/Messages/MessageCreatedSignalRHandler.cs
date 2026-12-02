using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using nextalk.Core.DTOs.Messages;
using nextalk.Core.Events.Messages;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.UnitOFWork;

namespace nextalk.Ef.Events.Handlers.Messages
{
    public sealed class MessageCreatedSignalRHandler(IChatRealtimeService realtimeService,IMapper mapper,IUnitOfWork unitOfWork) : IEventHandler<MessageCreatedEvent>
    {
        public async Task HandleAsync( MessageCreatedEvent @event, CancellationToken cancellationToken = default)
        {
            var message = await unitOfWork.Messages
             .GetWithDetailsAsync(@event.MessageId);

            if (message is null)
                return;

            var dto = mapper.Map<MessageDto>(message);

            await realtimeService.SendToConversationAsync(@event.ConversationId, "MessageSent", dto, cancellationToken);
        }
    }
}
