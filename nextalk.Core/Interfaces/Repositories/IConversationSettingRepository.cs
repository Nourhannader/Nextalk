using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Repositories
{
    public interface IConversationSettingRepository
    {
        Task<ConversationUserSettings?> GetAsync(Guid userId, Guid conversationId);
        Task AddAsync(ConversationUserSettings settings);
        Task<ConversationUserSettings> GetOrCreateSettingsAsync(Guid userId, Guid conversationId);
    }
}
