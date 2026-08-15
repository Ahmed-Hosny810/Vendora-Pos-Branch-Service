using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.BranchOperatingHours.Commands.SetWeeklySchedule
{
    public class SetBranchOperatingHoursCommandValidator
        : AbstractValidator<SetBranchOperatingHoursCommand>
    {
        public SetBranchOperatingHoursCommandValidator()
        {
            RuleFor(x => x.BranchId)
                .NotEmpty()
                .WithMessage("Branch Id is required.");

            RuleFor(x => x.OperatingHours)
                .NotNull()
                .WithMessage("Operating hours are required.")
                .Must(x => x.Count == 7)
                .WithMessage("Weekly schedule must contain exactly 7 days.")
                .Must(x => x.Select(d => d.DayOfWeek).Distinct().Count() == 7)
                .WithMessage("Weekly schedule must not contain duplicate days.");

            RuleForEach(x => x.OperatingHours)
                .SetValidator(new BranchOperatingHourItemDtoValidator());
        }
    }
}
