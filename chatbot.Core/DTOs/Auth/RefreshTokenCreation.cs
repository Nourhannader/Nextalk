using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using chatbot.Core.Models;

namespace chatbot.Core.DTOs.Auth
{
    public sealed record RefreshTokenCreation(RefreshToken Entity,string RawToken);
}
