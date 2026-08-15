using FluentValidation;


namespace Pos.BranchService.Application.Features.PosTerminals.Commands.UpdateCommand
{
    public class UpdatePosTerminalCommandValidator
        : AbstractValidator<UpdatePosTerminalCommand>
    {
        public UpdatePosTerminalCommandValidator()
        {
            RuleFor(x => x.BranchId)
                .NotEmpty()
                .WithMessage("Branch Id is required.");

            RuleFor(x => x.TerminalId)
                .NotEmpty()
                .WithMessage("Terminal Id is required.");

            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Terminal name is required.")
                .MaximumLength(150)
                .WithMessage("Terminal name must not exceed 150 characters.");

            RuleFor(x => x.DeviceCode)
                .NotEmpty()
                .WithMessage("Device code is required.")
                .MaximumLength(100)
                .WithMessage("Device code must not exceed 100 characters.")
                .Matches("^[A-Za-z0-9-_]+$")
                .WithMessage("Device code can contain only letters, numbers, hyphens, and underscores.");
        }
    }
}
