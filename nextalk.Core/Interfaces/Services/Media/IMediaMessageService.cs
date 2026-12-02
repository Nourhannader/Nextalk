using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.DTOs.Messages;

namespace nextalk.Core.Interfaces.Services
{
    public interface IMediaMessageService
    {
        Task<MessageDto> SendMediaAsync(SendMediaDto dto, Guid uploadBy,CancellationToken cancellationToken = default);

        Task<MediaDownloadResultDto> GetAttachmentAsync(Guid messageId,Guid attachmentId, Guid userId,CancellationToken cancellationToken = default);
    }
}
