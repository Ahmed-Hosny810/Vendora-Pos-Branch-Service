using Pos.BranchService.Domain.Constants;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Domain.Models
{
    public class Branch
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public string Code { get; set; } = null!;

        public string Name { get; set; } = null!;

        public string? Address { get; set; }

        public string? City { get; set; }

        public string? Phone { get; set; }

        public bool IsMain { get; set; }

        public string Status { get; set; } = BranchStatuses.Active;

        public string? ReceiptHeader { get; set; }

        public bool AllowNegativeStock { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();

        public bool IsActive => Status == BranchStatuses.Active;

        public void Activate()
        {
            Status = BranchStatuses.Active;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            if (IsMain)
                throw new InvalidOperationException("Main branch cannot be deactivated.");

            Status = BranchStatuses.Inactive;
            UpdatedAt = DateTime.UtcNow;
        }

        public void MarkAsMain()
        {
            if (Status != BranchStatuses.Active)
                throw new InvalidOperationException("Only active branches can be marked as main.");

            IsMain = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UnmarkAsMain()
        {
            IsMain = false;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
