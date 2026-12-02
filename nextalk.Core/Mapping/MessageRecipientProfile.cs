using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using nextalk.Core.DTOs.MessageStatus;
using nextalk.Core.Enums;
using nextalk.Core.Models;

namespace nextalk.Core.Mapping
{
    public class MessageRecipientProfile : Profile
    {
        public MessageRecipientProfile()
        {
            CreateMap<MessageRecipientStatus, MessageRecipientStatusDto>()
                .ForMember(
                    dest => dest.Status,
                    opt => opt.MapFrom(src =>
                        src.ReadAt.HasValue
                            ? MessageStatus.Read
                            : src.DeliveredAt.HasValue
                                ? MessageStatus.Delivered
                                : MessageStatus.Sent));
        }
    }
}
