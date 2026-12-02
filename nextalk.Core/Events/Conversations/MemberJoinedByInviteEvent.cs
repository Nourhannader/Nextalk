using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Events;

namespace nextalk.Core.Events.Conversations
{
    public sealed record MemberJoinedByInviteEvent( Guid ConversationId, Guid UserId,
    Guid InviteId,Guid InvitedByUserId, DateTime JoinedAt) : DomainEvent;
}
