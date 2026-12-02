using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Conversations
{
    public sealed record MemberRemovedEvent(Guid ConversationId,Guid UserId,
    Guid? RemovedByUserId,MemberRemovalType RemovalType, DateTime RemovedAt) : DomainEvent;
}
