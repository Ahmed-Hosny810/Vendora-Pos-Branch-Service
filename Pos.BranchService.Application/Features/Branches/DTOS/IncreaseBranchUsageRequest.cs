using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.Branches.DTOS
{
    public class IncreaseBranchUsageRequest
    {
        public Guid TenantId { get; set; }
    }
}
