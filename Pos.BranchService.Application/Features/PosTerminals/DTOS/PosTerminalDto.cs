using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.PosTerminals.DTOS
{
    public class PosTerminalDto
    {
        public Guid Id { get; set; }

        public Guid TenantId { get; set; }

        public Guid BranchId { get; set; }

        public string Name { get; set; } = null!;

        public string DeviceCode { get; set; } = null!;

        public string Status { get; set; } = null!;

        public DateTime? LastActiveAt { get; set; }
    }
}
