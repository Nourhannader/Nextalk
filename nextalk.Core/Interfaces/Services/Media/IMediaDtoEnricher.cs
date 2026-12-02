using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.Messages;
using nextalk.Core.Models;

namespace nextalk.Core.Interfaces.Services.Media
{
    public interface IMediaDtoEnricher
    {
        Task Enrich(Message message, MessageDto dto, CancellationToken cancellationToken = default);
    }
}
