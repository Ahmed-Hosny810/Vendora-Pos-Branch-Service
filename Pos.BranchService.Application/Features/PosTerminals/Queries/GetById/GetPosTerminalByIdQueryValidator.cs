using FluentValidation;


namespace Pos.BranchService.Application.Features.PosTerminals.Queries.GetById
{
    public class GetPosTerminalByIdQueryValidator
        : AbstractValidator<GetPosTerminalByIdQuery>
    {
        public GetPosTerminalByIdQueryValidator()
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
