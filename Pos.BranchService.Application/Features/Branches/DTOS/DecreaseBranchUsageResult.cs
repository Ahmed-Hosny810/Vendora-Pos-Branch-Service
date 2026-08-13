using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.Branches.DTOS
{
    public class DecreaseBranchUsageResult
    {
        public Guid TenantId { get; set; }
        public int UsedBranches { get; set; }
    }
}
