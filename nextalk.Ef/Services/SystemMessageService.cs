using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.UnitOFWork;
using nextalk.Core.Models;
using nextalk.Ef.Services.Helper;
using nextalk.Ef.UnitOfWork;

namespace nextalk.Ef.Services
{
    public class SystemMessageService : ISystemMessageService
    {
        private readonly SystemMessageHelper systemMessage;
        private readonly IUnitOfWork unitOfWork;
        public SystemMessageService(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
            systemMessage = new SystemMessageHelper(unitOfWork);
        }
        public async Task<Message> CreateAsync(Guid conversationId, SystemMessageType type, Guid? actorId = null, Guid? targetUserId = null)
        {
            var content = await systemMessage.BuildContentAsync(type, actorId,targetUserId);

            var message = new Message
            {
                Id = Guid.NewGuid(),

                ConversationId = conversationId,

                SenderId = actorId ?? Guid.Empty,

                Content = content,

                IsSystemMessage = true,

                SystemMessageType = type,

                SendAt = DateTime.UtcNow
            };

            await unitOfWork.Messages.AddAsync( message);

            await unitOfWork.SaveChangesAsync();

            return message;
        }
    }
    
}
