using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.BranchOperatingHours.Commands.UpdateDay
{
    public class UpdateBranchOperatingHourCommandValidator
        : AbstractValidator<UpdateBranchOperatingHourCommand>
    {
        public UpdateBranchOperatingHourCommandValidator()
        {
            RuleFor(x => x.BranchId)
                .NotEmpty()
                .WithMessage("Branch Id is required.");

            RuleFor(x => x.DayOfWeek)
                .IsInEnum()
                .WithMessage("Invalid day of week.");

            When(x => x.IsClosed, () =>
            {
                RuleFor(x => x.OpenTime)
                    .Null()
                    .WithMessage("Open time must be empty when the branch is closed.");

                RuleFor(x => x.CloseTime)
                    .Null()
                    .WithMessage("Close time must be empty when the branch is closed.");
            });

            When(x => !x.IsClosed, () =>
            {
                RuleFor(x => x.OpenTime)
                    .NotNull()
                    .WithMessage("Open time is required when the branch is open.");

                RuleFor(x => x.CloseTime)
                    .NotNull()
                    .WithMessage("Close time is required when the branch is open.");

                RuleFor(x => x)
                    .Must(x => x.OpenTime.HasValue &&
                               x.CloseTime.HasValue &&
                               x.CloseTime.Value > x.OpenTime.Value)
                    .WithMessage("Close time must be after open time.");
            });
        }
    }
}
