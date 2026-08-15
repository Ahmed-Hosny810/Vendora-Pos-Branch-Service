using FluentValidation;


namespace Pos.BranchService.Application.Features.PosTerminals.Queries.GetByBranchId
{
    public class GetPosTerminalsByBranchIdQueryValidator
        : AbstractValidator<GetPosTerminalsByBranchIdQuery>
    {
        public GetPosTerminalsByBranchIdQueryValidator()
        {
            RuleFor(x => x.BranchId)
                .NotEmpty()
                .WithMessage("Branch Id is required.");
        }
    }
}
