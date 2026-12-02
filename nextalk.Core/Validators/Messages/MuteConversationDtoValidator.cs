using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.Messages;
using FluentValidation;

namespace nextalk.Core.Validators.Messages
{
    public class MuteConversationDtoValidator : AbstractValidator<MuteConversationDto>
    {
        public MuteConversationDtoValidator()
        {
            RuleFor(x => x.Duration)
                .IsInEnum();
        }
    }
}
