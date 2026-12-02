using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Events.Media;
using nextalk.Core.Interfaces.BackgroundJobs;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Ef.Events.Handlers.Media
{
    public sealed class MediaProcessingRequestedHandler(IMediaJobDispatcher jobDispatcher) : IEventHandler<MediaProcessingRequestedEvent>
    {
        public Task HandleAsync( MediaProcessingRequestedEvent @event,CancellationToken cancellationToken = default)
        {
            foreach (var fileId in @event.StoredFileIds)
            {
                cancellationToken.ThrowIfCancellationRequested();

                jobDispatcher.EnqueueAttachmentProcessing(fileId);
            }

            return Task.CompletedTask;
        }
    }
}
