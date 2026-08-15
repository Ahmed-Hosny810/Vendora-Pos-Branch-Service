using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.PosTerminals.Commands.DeactivateCommand
{
    public class DeactivatePosTerminalCommandValidator: AbstractValidator<DeactivatePosTerminalCommand>
    {
        public DeactivatePosTerminalCommandValidator()
        {
            RuleFor(x => x.BranchId)
                .NotEmpty()
                .WithMessage("Branch Id is required.");

            RuleFor(x => x.TerminalId)
                .NotEmpty()
                .WithMessage("Terminal Id is required.");
        }
    }
}
