using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.BranchOperatingHours.DTOS
{
    public class BranchOperatingHourDto
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid BranchId { get; set; }

        public DayOfWeek DayOfWeek { get; set; }

        public TimeOnly? OpenTime { get; set; }

        public TimeOnly? CloseTime { get; set; }

        public bool IsClosed { get; set; }
    }
}
