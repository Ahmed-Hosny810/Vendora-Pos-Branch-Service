using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Domain.Models
{
    public class BranchOperatingHour
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid BranchId { get; set; }

        public DayOfWeek DayOfWeek { get; set; }

        public TimeOnly? OpenTime { get; set; }

        public TimeOnly? CloseTime { get; set; }

        public bool IsClosed { get; set; }

        public void SetHours(
            TimeOnly? openTime,
            TimeOnly? closeTime,
            bool isClosed)
        {
            if (isClosed)
            {
                OpenTime = null;
                CloseTime = null;
                IsClosed = true;
                return;
            }

            if (!openTime.HasValue)
                throw new ArgumentException("Open time is required when branch is not closed.");

            if (!closeTime.HasValue)
                throw new ArgumentException("Close time is required when branch is not closed.");

            if (closeTime.Value <= openTime.Value)
                throw new ArgumentException("Close time must be after open time.");

            OpenTime = openTime;
            CloseTime = closeTime;
            IsClosed = false;
        }
    }
}
