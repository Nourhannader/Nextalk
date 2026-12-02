using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using nextalk.Core.DTOs.UserConnection;
using nextalk.Core.Models;

namespace nextalk.Core.Mapping
{
    public class ConnectionProfile:Profile
    {
        public ConnectionProfile()
        {
            CreateMap<UserConnection, UserConnectionDto>();
            CreateMap<UserConnectionDto, UserConnection>();
        }
    }
}
