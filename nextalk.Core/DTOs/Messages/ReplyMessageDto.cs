using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;

namespace nextalk.Core.DTOs.Messages
{
    public class ReplyMessageDto
    {
        public Guid ConversationId { get; set; }

        // Original message
        public Guid MessageId { get; set; }

        public string Content { get; set; }
            = string.Empty;

        public MessageType Type { get; set; }
            = MessageType.Text;
    }
}
