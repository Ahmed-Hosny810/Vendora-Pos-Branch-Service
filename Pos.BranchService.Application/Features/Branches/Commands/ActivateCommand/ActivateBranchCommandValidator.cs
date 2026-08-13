using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.Branches.Commands.ActivateCommand
{
    public class ActivateBranchCommandValidator:AbstractValidator<ActivateBranchCommand>
    {
        public ActivateBranchCommandValidator()
        {
            RuleFor(x => x.BranchId)
                .NotEmpty()
                .WithMessage("BranchId is required.");

        }
    }
}
