using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using nextalk.Core.DTOs;
using nextalk.Core.DTOs.InviteGroup;
using nextalk.Core.Models;

namespace nextalk.Core.Mapping
{
    public class ConversationMappingProfile:Profile
    {
        public ConversationMappingProfile()
        {
            CreateMap<Conversation, ConversationDetailsDto>()
                .ForMember(d => d.MembersCount, opt => opt.MapFrom(s => s.Members.Count(m => m.LeftAt == null && m.IsBanned)));
            CreateMap<ConversationMember, ConversationMemberDetailsDto>()
                .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.User.UserName))
                .ForMember(d => d.ProfileImageUrl, opt => opt.MapFrom(s => s.User.ProfileImage != null ? s.User.ProfileImage.FileUrl : null));
            CreateMap<ConversationMember, ConversationMemberDto>()
                .ForMember(d => d.UserName, opt => opt.MapFrom(s => s.User.UserName))
                .ForMember(d => d.ProfileImageUrl, opt => opt.MapFrom(s => s.User.ProfileImage != null ? s.User.ProfileImage.FileUrl : null));


            CreateMap<ConversationUserSettings, ConversationSettingsDto>();
            CreateMap<GroupInvite, GroupInviteDto>();
            CreateMap<StoredFile, ConversationImageDto>()
             .ForMember(
               d => d.Id,
               o => o.MapFrom(s => s.Id))
             .ForMember(
                d => d.FileName,
                o => o.MapFrom(s =>
                s.OriginalFileName))
             .ForMember(
                d => d.Url,
                o => o.MapFrom(s => s.FileUrl)); 

            CreateMap<CreateGroupDto, Conversation>()
               .ForMember(d => d.Id, opt => opt.Ignore())
               .ForMember(d => d.Type,opt => opt.Ignore())
               .ForMember( d => d.CreatedById, opt => opt.Ignore())
               .ForMember(d => d.CreatedAt,opt => opt.Ignore())
               .ForMember(d => d.Image,opt => opt.Ignore())
               .ForMember(d => d.ImageId,opt => opt.Ignore())
               .ForMember( d => d.Members, opt => opt.Ignore())
               .ForMember(d => d.Messages,opt => opt.Ignore());
        }
    }
}
