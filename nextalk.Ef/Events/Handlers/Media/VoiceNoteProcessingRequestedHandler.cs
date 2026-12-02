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
    public sealed class VoiceNoteProcessingRequestedHandler(IMediaJobDispatcher jobDispatcher)  : IEventHandler<VoiceNoteProcessingRequestedEvent>
    {
        public Task HandleAsync(VoiceNoteProcessingRequestedEvent @event,CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            jobDispatcher.EnqueueVoiceNoteProcessing(@event.VoiceNoteId);

            return Task.CompletedTask;
        }
    }
}
