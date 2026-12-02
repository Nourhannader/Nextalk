using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.Enums;

namespace nextalk.Core.DTOs.Reactions
{
    public class ReactToMessageRequest
    {
        public ReactionType Type { get; set; }
    }
}
