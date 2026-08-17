using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.Branches.Commands.UpdateCommand
{
    public class UpdateBranchCommandValidator: AbstractValidator<UpdateBranchCommand>
    {
        public UpdateBranchCommandValidator()
        {
            RuleFor(x => x.BranchId)
                .NotEmpty()
                .WithMessage("Branch Id is required.");

            RuleFor(x => x.NameEn)
                .NotEmpty()
                .WithMessage("English branch name is required.")
                .MaximumLength(150)
                .WithMessage("English branch name must not exceed 150 characters.");

            RuleFor(x => x.NameAr)
                .MaximumLength(150)
                .WithMessage("Arabic branch name must not exceed 150 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.NameAr));

            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Branch code is required.")
                .MaximumLength(50)
                .WithMessage("Branch code must not exceed 50 characters.")
                .Matches("^[A-Za-z0-9-_]+$")
                .WithMessage("Branch code can contain only letters, numbers, hyphens, and underscores.");

            RuleFor(x => x.Address)
                .MaximumLength(500)
                .WithMessage("Address must not exceed 500 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Address));

            RuleFor(x => x.City)
                .MaximumLength(100)
                .WithMessage("City must not exceed 100 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.City));

            RuleFor(x => x.Phone)
                .MaximumLength(30)
                .WithMessage("Phone number must not exceed 30 characters.")
                .Matches(@"^[0-9+\-\s()]+$")
                .WithMessage("Phone number format is invalid.")
                .When(x => !string.IsNullOrWhiteSpace(x.Phone));

            RuleFor(x => x.ReceiptHeader)
                .MaximumLength(500)
                .WithMessage("Receipt header must not exceed 500 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.ReceiptHeader));
        }
    }
}
