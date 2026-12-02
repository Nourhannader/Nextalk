using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using nextalk.Core.DTOs;
using nextalk.Core.Interfaces.Validators;
using FluentValidation;

namespace nextalk.Core.Validators.Groups
{
    public class UpdateGroupDtoValidator:AbstractValidator<UpdateGroupDto>
    {
        private readonly IFileValidationService _validationService;
        public UpdateGroupDtoValidator(IFileValidationService validationService)
        {
            _validationService = validationService;

            RuleFor(x => x.Title)
            .Must(title =>
                title == null ||
                !string.IsNullOrWhiteSpace(title))
            .WithMessage(
                "Group title cannot be empty.");

            RuleFor(x => x.Title)
                .MaximumLength(100)
                .When(x => x.Title != null);

            RuleFor(x => x.Description)
                .MaximumLength(500)
                .When(x => x.Description != null);

           
        }
    }
}
