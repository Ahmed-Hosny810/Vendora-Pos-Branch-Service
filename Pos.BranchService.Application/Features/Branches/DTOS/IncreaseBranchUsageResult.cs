using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Features.Branches.DTOS
{
    public class IncreaseBranchUsageResult
    {
        public Guid TenantId { get; set; }
        public int UsedBranches { get; set; }
        public int MaxBranches { get; set; }
    }
}
