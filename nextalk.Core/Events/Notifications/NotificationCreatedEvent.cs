using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Notifications
{
    public sealed record NotificationCreatedEvent(Guid NotificationId, Guid UserId,
    NotificationType Type, string Title, string Body, Guid? ConversationId,Guid? MessageId, string? Data,
    DateTime CreatedAt, bool SendRealtime, bool SendPush, bool SoundEnabled) : DomainEvent;
}
