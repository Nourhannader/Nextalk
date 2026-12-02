using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Interfaces.BackgroundJobs;
using nextalk.Core.Interfaces.Services.Media;
using nextalk.Core.Models;
using Hangfire;
using Microsoft.Extensions.Logging;

namespace nextalk.Ef.Jobs
{
    [Queue("media")]
    [AutomaticRetry(Attempts = 3)]
    public  sealed class MediaProcessingJob(IMediaProcessingService mediaService,ILogger<MediaProcessingJob> logger) : IMediaProcessingJob
    {

        public async Task ProcessAttachmentAsync(Guid storedFileId)
        {
            logger.LogInformation("Starting attachment processing: {FileId}", storedFileId);

            await mediaService.ProcessAttachmentAsync(storedFileId);

            logger.LogInformation("Attachment processing finished: {FileId}", storedFileId);
        }

        public async Task ProcessVoiceNoteAsync(Guid voiceNoteId)
        {
            logger.LogInformation("Starting voice note processing: {VoiceNoteId}", voiceNoteId);

            await mediaService.ProcessVoiceNoteAsync(voiceNoteId);

            logger.LogInformation("Voice note processing finished: {VoiceNoteId}", voiceNoteId);
        }
    }
}
