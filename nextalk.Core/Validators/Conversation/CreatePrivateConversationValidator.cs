using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using FluentValidation;

namespace nextalk.Core.Validators.Conversation
{
    public class CreatePrivateConversationValidator:AbstractValidator<CreatePrivateConversationDto>
    {
        public CreatePrivateConversationValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty()
                .WithMessage("User id is required");
        }
    }
}
