using FluentValidation;


namespace Pos.BranchService.Application.Features.PosTerminals.Queries.GetActiveByBranch
{
    public class GetActivePosTerminalsByBranchIdQueryValidator
        : AbstractValidator<GetActivePosTerminalsByBranchIdQuery>
    {
        public GetActivePosTerminalsByBranchIdQueryValidator()
        {
            RuleFor(x => x.BranchId)
                .NotEmpty()
                .WithMessage("Branch Id is required.");
        }
    }
}
