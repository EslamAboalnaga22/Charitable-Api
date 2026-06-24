using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace CheritableApi_CleanArch_CQRS.Application.Commands
{
    public class AddFamilyCommandValidator : AbstractValidator<AddFamilyCommand>
    {
        public AddFamilyCommandValidator()
        {
            RuleFor(x => x.familyRequest.Name)
                .NotEmpty().WithErrorCode("Must Write Name")
                .MaximumLength(50).WithMessage("Not More than 50");

        }
    }
}
