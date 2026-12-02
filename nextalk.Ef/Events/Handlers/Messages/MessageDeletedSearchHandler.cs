using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Events.Messages;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Search;
using nextalk.Core.Interfaces.Services;

namespace nextalk.Ef.Events.Handlers.Messages
{
    public sealed class MessageDeletedSearchHandler(IMessageSearchIndex searchIndex) : IEventHandler<MessageDeletedEvent>
    {
        public async Task HandleAsync( MessageDeletedEvent @event, CancellationToken cancellationToken = default)
        {
            if (@event.DeleteType != MessageDeleteType.ForEveryone)
            {
                return;
            }

            await searchIndex.DeleteAsync( @event.MessageId);
        }
    }
}
