using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.Branches.Commands.DeactivateCommand
{
    public class DeactivateBranchCommandValidator:AbstractValidator<DeactivateBranchCommand>
    {
        public DeactivateBranchCommandValidator()
        {
            RuleFor(x => x.BranchId)
                .NotEmpty()
                .WithMessage("Branch Id is required.");
        }
    }
}
