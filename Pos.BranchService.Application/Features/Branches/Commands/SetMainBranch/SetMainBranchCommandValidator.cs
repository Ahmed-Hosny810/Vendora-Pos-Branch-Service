using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.Branches.Commands.SetMainBranch
{
    public class SetMainBranchCommandValidator: AbstractValidator<SetMainBranchCommand>
    {
        public SetMainBranchCommandValidator()
        {
            RuleFor(x => x.BranchId)
                .NotEmpty()
                .WithMessage("Branch Id is required.");
        }
    }
}
