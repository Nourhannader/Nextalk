using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using nextalk.Core.DTOs.Messages;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.Services.Media;
using nextalk.Core.Models;

namespace nextalk.Ef.Services.Media
{
    public class MediaDtoEnricher : IMediaDtoEnricher
    {
        private readonly IStorageService _storageService;

        public MediaDtoEnricher(IStorageService storageService)
        {
            _storageService = storageService;
        }

        public Task Enrich(Message message, MessageDto dto, CancellationToken cancellationToken = default)
        {
            for (var i = 0; i < message.Attachments.Count; i++)
            {
                var attachment = message.Attachments
                        .OrderBy(x => x.Order)
                        .ElementAt(i);

                var file = attachment.StoredFile;

                var dtoAttachment = dto.attachments[i];

                dtoAttachment.File.FileUrl =
                     _storageService.GetFileUrl(file.StorageKey, file.Provider)
                    ?? string.Empty;

                if (file.ThumbnailFileId.HasValue && file.ThumbnailFile != null)
                {
                    dtoAttachment.File.ThumbnailUrl = _storageService.GetFileUrl(file.ThumbnailFile.StorageKey, file.Provider);
                }
            }

            if (message.VoiceNote != null &&
                dto.VoiceNote != null)
            {
                dto.VoiceNote.FileUrl = _storageService
                        .GetFileUrl(message.VoiceNote.File.StorageKey, message.VoiceNote.File.Provider)
                    ?? string.Empty;

                dto.VoiceNote.Waveform = DeserializeWaveform(message.VoiceNote.Waveform);
            }

            return Task.CompletedTask;
        }

        private static List<double> DeserializeWaveform(string waveform)
        {
            if (string.IsNullOrWhiteSpace(waveform))
                return [];

            try
            {
                return JsonSerializer.Deserialize<List<double>>(
                           waveform)
                       ?? [];
            }
            catch (JsonException)
            {
                return [];
            }
        }
    }
}
