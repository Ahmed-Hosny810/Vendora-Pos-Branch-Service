using Pos.BranchService.Domain.Constants;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Domain.Models
{
    public class PosTerminal
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid BranchId { get; set; }

        public string Name { get; set; } = null!;

        public string DeviceCode { get; set; } = null!;

        public string Status { get; set; } = PosTerminalStatuses.Active;

        public DateTime? LastActiveAt { get; set; }

        public bool IsActive => Status == PosTerminalStatuses.Active;

        public void Activate()
        {
            Status = PosTerminalStatuses.Active;
        }

        public void Deactivate()
        {
            Status = PosTerminalStatuses.Inactive;
        }

        public void MarkAsActiveNow()
        {
            LastActiveAt = DateTime.UtcNow;
        }
    }
}
