using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Events.Messages;
using nextalk.Core.Interfaces.Events;
using nextalk.Core.Interfaces.Search;
using nextalk.Core.Interfaces.Services;

namespace nextalk.Ef.Events.Handlers.Messages
{
    public sealed class MessageEditedSearchHandler(IMessageSearchIndex searchIndex): IEventHandler<MessageEditedEvent>
    {
        public async Task HandleAsync( MessageEditedEvent @event,CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(@event.Content))
            {
                await searchIndex.DeleteAsync(@event.MessageId);

                return;
            }

            await searchIndex.UpdateContentAsync( @event.MessageId, @event.Content);
        }
    }
}
