using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;

namespace nextalk.Core.DTOs
{
    public class GroupMemberDto
    {
        public Guid UserId { get; set; }

        public string UserName { get; set; } = string.Empty;

        public ConversationRole Role { get; set; }

        public DateTime JoinedAt { get; set; }
    }
}
