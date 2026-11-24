using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using chatbot.Core.DTOs.Notifications;
using chatbot.Core.DTOs;
using chatbot.Core.Enums;
using chatbot.Core.Interfaces.Repositories;
using chatbot.Core.Interfaces.Services;
using chatbot.Core.Interfaces.UnitOFWork;
using chatbot.Core.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using chatbot.Ef.Outbox;
using chatbot.Core.Events.Notifications;

namespace chatbot.Ef.Services
{
    public class NotificationService(IUnitOfWork unitOfWork,INotificationDecisionService decisionService,ILogger<NotificationService> logger,
        OutboxMessageFactory outboxMessageFactory,TimeProvider timeProvider) : INotificationService
    {
        public async Task<PagedResultDto<NotificationDto>> GetAsync(Guid userId, int pageNumber, int pageSize)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId is required.");

            pageNumber = Math.Max(1, pageNumber);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var notifications = await unitOfWork.Notifications.GetUserNotificationsAsync(userId, pageNumber, pageSize);

            var totalCount = await unitOfWork.Notifications.GetTotalCountAsync(userId);

            return new PagedResultDto<NotificationDto>
            {
                Items = notifications.Select(n => new NotificationDto
                {
                    Id = n.Id,
                    Type = n.Type,
                    Title = n.Title,
                    Body = n.Body,
                    ReferenceId = n.ReferenceId,
                    Data = n.Data,
                    IsRead = n.IsRead,
                    ReadAt = n.ReadAt,
                    CreatedAt = n.CreatedAt
                }).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }

        public async Task<int> GetUnreadCountAsync(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId is required.");
            return await unitOfWork.Notifications.GetUnreadCountAsync(userId);
        }

        public async Task MarkAllAsReadAsync(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId is required.");
            await unitOfWork.Notifications.MarkAllAsReadAsync(userId);
            await unitOfWork.SaveChangesAsync();
        }

        public async Task MarkAsReadAsync(Guid userId, Guid notificationId)
        {
            if (userId == Guid.Empty || notificationId == Guid.Empty)
                throw new ArgumentException("Invalid user or notification ID.");
            await unitOfWork.Notifications.MarkAsReadAsync(userId, notificationId);
            await unitOfWork.SaveChangesAsync();
        }

        public async Task SendAsync(Guid userId, NotificationType type, string title, string body,Guid conversationId ,NotificationOptions? options = null)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("UserId is required.");

            if (conversationId == Guid.Empty)
                throw new ArgumentException("ConversationId is required.");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Notification title is required.");

            if (string.IsNullOrWhiteSpace(body))
                throw new ArgumentException("Notification body is required.");

            options ??= new NotificationOptions();
            var now = timeProvider.GetUtcNow().UtcDateTime;

            var decision = await decisionService.GetOptionsAsync(userId, type, options.ConversationId, options.MessageId);

            var saveToDatabase = decision.SaveToDatabase && options.SaveToDatabase;

            var sendRealtime = decision.SendRealtimeNotification && options.SendRealtimeNotification;

            var sendPush = decision.SendPush && options.SendPush;

            //nothing to do, return early
            if (!saveToDatabase && !sendRealtime && !sendPush)
                return;

            var notificationId = Guid.NewGuid();

            var serializedData = options.Data is not null
                ? JsonSerializer.Serialize(options.Data) : null;

            if (saveToDatabase)
            {
               var notification = new Notification
                {
                    Id = notificationId,
                    UserId = userId,
                    Type = type,
                    Title = title,
                    Body = body,
                    ReferenceId = options.MessageId?.ToString(),
                    Data = serializedData,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow
                };

                await unitOfWork.Notifications.AddAsync(notification);

            }

            if (sendRealtime || sendPush)
            {
                var domainEvent = new NotificationCreatedEvent(notificationId, userId, type,
                    title, body, conversationId, options.MessageId,serializedData, now,sendRealtime, sendPush,options.SoundEnabled);

                var outboxMessage =outboxMessageFactory.Create(domainEvent);

                await unitOfWork.OutboxMessages.AddAsync(outboxMessage);
            }

            await unitOfWork.SaveChangesAsync();
            logger.LogInformation(
           "Notification processing requested. NotificationId: {NotificationId}, UserId: {UserId}, Database: {SaveToDatabase}, Realtime: {SendRealtime}, Push: {SendPush}",
            notificationId,userId, saveToDatabase, sendRealtime, sendPush);
        }
    }
}
