using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using nextalk.Core.DTOs;
using nextalk.Core.DTOs.Messages;
using nextalk.Core.DTOs.Notifications;
using nextalk.Core.Models;

namespace nextalk.Core.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            //Message
            CreateMap<Message, MessageDto>();
            CreateMap<Message,MessageSearchDto>();

            //Conversation
            CreateMap<Conversation, ConversationDto>();
            CreateMap<Conversation, ConversationSearchDto>()
                .ForMember(
                   dest => dest.LastMessageAt,
                   opt => opt.MapFrom(src => src.Messages.OrderBy(m => m.SendAt).Take(1).Select(m  => m.SendAt))
                );

            //ConversationMember
            CreateMap<ConversationMember, ConversationMemberDto>()
                .ForMember(
                   dest => dest.UserName,
                   opt => opt.MapFrom(src => src.User.UserName)
                );
            //notification
            CreateMap<Notification, NotificationDto>();
            
            

        }
    }
}
