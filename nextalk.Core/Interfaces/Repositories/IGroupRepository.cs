using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Repositories
{
    public interface IGroupRepository
    {
        Task<Conversation?> GetByIdAsync(Guid conversationId);

        Task<Conversation?> GetWithMembersAsync(Guid conversationId);

        Task<Conversation?> GetWithImageAsync(Guid conversationId);
    }
}
