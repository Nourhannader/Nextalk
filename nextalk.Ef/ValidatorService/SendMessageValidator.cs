using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.DTOs.Messages;
using FluentValidation;

namespace nextalk.Ef.ValidatorService
{
    public class SendMessageValidator:AbstractValidator<SendMessageDto>
    {
        public SendMessageValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty()
                .MaximumLength(4000);
            RuleFor(x => x.ConversationId)
                .NotEmpty();

        }
    }
}
