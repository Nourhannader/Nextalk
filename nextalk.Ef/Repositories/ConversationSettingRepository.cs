using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.Repositories;
using nextalk.Core.Models;
using nextalk.Ef.Data;
using Microsoft.EntityFrameworkCore;

namespace nextalk.Ef.Repositories
{
    public sealed class ConversationSettingRepository(ApplicationDbContext context) : IConversationSettingRepository
    {
        public Task AddAsync(ConversationUserSettings settings)
        {
            return context.Settings.AddAsync(settings).AsTask();
        }

        public Task<ConversationUserSettings?> GetAsync(Guid userId, Guid conversationId)
        {
            return context.Settings.FirstOrDefaultAsync(x => x.UserId == userId && x.ConversationId == conversationId);
        }

        public async Task<ConversationUserSettings> GetOrCreateSettingsAsync(Guid userId, Guid conversationId)
        {
            var settings = await GetAsync(userId, conversationId);

            if (settings != null)
                return settings;

            settings = new ConversationUserSettings
            {
                Id=Guid.NewGuid(),
                UserId = userId,
                ConversationId = conversationId
            };

           await context.Settings.AddAsync(settings);

            return settings;

        }
    }
}
