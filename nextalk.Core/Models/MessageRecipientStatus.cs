using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;

namespace nextalk.Core.Models
{
    public class MessageRecipientStatus : BaseEntity
    {
        public Guid MessageId { get; set; } 
        public Message Message { get; set; } = null!;
        public Guid RecipientId { get; set; } 
        public ApplicationUser Recipient { get; set; } = null!;

        public MessageStatus Status { get; set; } = MessageStatus.Sent;
        public DateTime? SentAt { get; set; }
        public DateTime? ReadAt { get; set; }
        public DateTime? DeliveredAt { get; set; }

    }
}
