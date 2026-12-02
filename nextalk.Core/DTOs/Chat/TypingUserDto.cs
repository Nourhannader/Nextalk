using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace nextalk.Core.DTOs.Chat
{
    public sealed class TypingUserDto
    {
        public Guid ConversationId { get; set; }

        public Guid UserId { get; set; }
    }
}
