using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.Messages;
using nextalk.Core.Enums;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Services
{
    public interface IMessageReactionService
    {
        Task<MessageReactionDto> ToggleReactionAsync(Guid userId, AddReactionDto dto);

        Task<List<MessageReactionDto>> GetByMessageIdAsync(Guid userId,Guid messageId);

    }
}
