using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.DTOs.Messages;

namespace nextalk.Core.Interfaces.Services
{
    public interface IVoiceNoteService
    {
        Task<MessageDto> SendAsync(SendVoiceNoteDto dto,Guid userId,CancellationToken cancellationToken = default);
    }
}
