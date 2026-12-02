using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.MessageStatus;
using FluentValidation;

namespace nextalk.Core.Validators.MessageStatus
{
    public class MarkReadDtoValidator : AbstractValidator<MarkReadDto>
    {
        public MarkReadDtoValidator()
        {
            RuleFor(x => x.ConversationId)
                .NotEmpty();

            RuleFor(x => x.LastMessageId)
                .NotEmpty();
        }
    }
}
