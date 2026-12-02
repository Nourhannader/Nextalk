using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs.Reactions;
using FluentValidation;

namespace nextalk.Core.Validators.MessageReactions
{
    public class ReactToMessageRequestValidator : AbstractValidator<ReactToMessageRequest>
    {
        public ReactToMessageRequestValidator()
        {
            RuleFor(x => x.Type)
                .IsInEnum();
        }
    }
}
