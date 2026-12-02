using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;
using nextalk.Core.Interfaces.Services;
using nextalk.Core.Interfaces.Services.Media;

namespace nextalk.Ef.Services.Media
{
    public class FileProcessorFactory(IImageProcessorService imageProcessor,IAudioProcessorService audioProcessor,IVideoProcessorService videoProcessor) :IFileProcessorFactory
    {
        public IFileProcessorService GetProcessor(MediaType mediaType)
        {
            return mediaType switch
            {
                MediaType.Image =>
                    imageProcessor,

                 MediaType.Video =>
                    videoProcessor,

                MediaType.Audio =>
                    audioProcessor,

                _ => throw new NotSupportedException(
                    $"Processing category '{mediaType}' is not supported.")
            };
        }


    }
}
