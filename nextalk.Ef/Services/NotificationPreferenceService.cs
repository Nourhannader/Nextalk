using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using nextalk.Core.DTOs.Notifications;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.UnitOFWork;
using nextalk.Core.Models;
using nextalk.Ef.UnitOfWork;

namespace nextalk.Ef.Services
{
    public sealed class NotificationPreferenceService(IUnitOfWork unitOfWork,IMapper mapper) : INotificationPreferenceService
    {
        public async Task<NotificationPreferencesDto> GetAsync(Guid userId)
        {
            var preference = await unitOfWork.NotificationPreference.GetByUserIdAsync(userId);

            if (preference is null)
            {
                preference = CreateDefaultPreferences(userId);

                await unitOfWork.NotificationPreference.AddAsync(preference);

                await unitOfWork.SaveChangesAsync();
            }

            return mapper.Map<NotificationPreferencesDto>(preference);

        }

        public async Task UpdateAsync(Guid userId, UpdateNotificationPreferencesDto dto)
        {
            var preference = await unitOfWork.NotificationPreference.GetByUserIdAsync(userId);

            if (preference is null)
            {
                preference = CreateDefaultPreferences(userId);

                await unitOfWork.NotificationPreference.AddAsync(preference);
            }

            preference.NewMessages = dto.NewMessages;
            preference.MessageReactions = dto.MessageReactions;
            preference.MessageReplies = dto.MessageReplies;
            preference.Mentions = dto.Mentions;
            preference.PushNotifications = dto.PushNotifications;
            preference.SoundEnabled = dto.SoundEnabled;
            await unitOfWork.SaveChangesAsync();
        }

        private static NotificationPreferences CreateDefaultPreferences( Guid userId)
        {
            return new NotificationPreferences
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                NewMessages = true,
                MessageReactions = true,
                MessageReplies = true,
                Mentions = true,
                PushNotifications = true,
                SoundEnabled = true
            };
        }

    }
}
