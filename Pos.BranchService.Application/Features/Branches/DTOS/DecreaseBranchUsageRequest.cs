using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.Branches.DTOS
{
    public class DecreaseBranchUsageRequest
    {
        public Guid TenantId { get; set; }
    }
}
