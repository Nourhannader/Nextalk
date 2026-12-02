using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Media
{
    public sealed record VoiceNoteProcessedEvent(Guid MessageId, Guid ConversationId, Guid VoiceNoteId,
    double DurationSeconds, string Waveform, DateTime ProcessedAt) : DomainEvent;
}
