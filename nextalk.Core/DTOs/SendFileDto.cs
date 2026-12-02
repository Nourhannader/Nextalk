using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;

namespace nextalk.Core.DTOs
{
    public class SendFileDto
    {
        public Guid UserId { get; set; }

        public Guid ConversationId { get; set; }

        public string Caption { get; set; } = string.Empty; 

        public MessageType Type { get; set; }

        public string? FileName { get; set; }
        public long? FileSize { get; set; }
        public string? FileUrl { get; set; }
    }
}
