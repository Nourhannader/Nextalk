using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;

namespace nextalk.Core.Interfaces.Services
{
    public interface IFileProcessorService
    {
        Task<MediaProcessingResultDto> ProcessAsync(Stream stream, string contentType, CancellationToken cancellationToken = default);

    }
}
