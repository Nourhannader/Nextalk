using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using nextalk.Core.DTOs;
using nextalk.Core.Models;

namespace nextalk.Core.Mapping
{
    public class SearchProfile:Profile
    {
        public SearchProfile()
        {
            CreateMap<ApplicationUser, UserSearchDto>();
            CreateMap<Message, MessageSearchDto>();
            CreateMap<Conversation, ConversationSearchDto>();
            CreateMap<StoredFile, FileSearchDto>();

        }
    }
}
