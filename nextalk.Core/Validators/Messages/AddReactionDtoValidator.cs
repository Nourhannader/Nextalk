using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.Messages;
using FluentValidation;

namespace nextalk.Core.Validators.Messages
{
    public class AddReactionDtoValidator : AbstractValidator<AddReactionDto>
    {
        public AddReactionDtoValidator()
        {
            RuleFor(x => x.MessageId)
                .NotEmpty();

            RuleFor(x => x.ReactionType)
                .IsInEnum();
        }
    }
}
