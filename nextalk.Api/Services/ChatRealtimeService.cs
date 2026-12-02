using nextalk.Api.Hubs;
using nextalk.Core.DTOs;
using nextalk.Core.DTOs.Messages;
using nextalk.Core.DTOs.MessageStatus;
using nextalk.Core.Enums;
using nextalk.Core.Helper;
using nextalk.Core.Interfaces.Manager;
using nextalk.Core.Interfaces.Services;
using Microsoft.AspNetCore.SignalR;

namespace nextalk.Api.Services
{
    public sealed class ChatRealtimeService : IChatRealtimeService
    {
        private readonly IHubContext<ChatHub> _hubContext;

        public ChatRealtimeService(IHubContext<ChatHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public Task SendToConversationAsync(Guid conversationId, string method,object payload, CancellationToken cancellationToken = default)
        {
            var groupName =ChatHubConstants.GetConversationGroup(conversationId);

            return _hubContext.Clients
                .Group(groupName)
                .SendAsync(method, payload, cancellationToken);
        }

        public Task SendToUserAsync(Guid userId,string method,object payload,CancellationToken cancellationToken = default)
        {
            return _hubContext.Clients
                .User(userId.ToString())
                .SendAsync(method, payload, cancellationToken);
        }

        public Task MediaProcessedAsync(Guid conversationId,Guid messageId,CancellationToken cancellationToken)
        {
            return SendToConversationAsync(
                conversationId,
                nameof(IChatClient.MediaProcessed),
                new
                {
                    ConversationId = conversationId,
                    MessageId = messageId
                },
                cancellationToken);
        }

        public Task VoiceNoteProcessedAsync( Guid conversationId,Guid messageId, CancellationToken cancellationToken)
        {
            return SendToConversationAsync(
                conversationId,
                nameof(IChatClient.VoiceNoteProcessed),
                new
                {
                    ConversationId = conversationId,
                    MessageId = messageId
                },
                cancellationToken);
        }

        public Task MessageDeletedForUserAsync(Guid userId, MessageDeletedForUserDto dto)
        {
            return SendToUserAsync(userId, nameof(IChatClient.MessageDeletedForUser),dto);
        }
    }

}
