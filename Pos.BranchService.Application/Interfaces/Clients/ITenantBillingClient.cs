using Pos.BranchService.Application.Features.Branches.DTOS;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Interfaces.Clients
{
    public interface ITenantBillingClient
    {
        Task<IncreaseBranchUsageResult> IncreaseBranchUsageAsync(IncreaseBranchUsageRequest request, CancellationToken cancellationToken);
        Task<DecreaseBranchUsageResult> DecreaseBranchUsageAsync(DecreaseBranchUsageRequest request, CancellationToken cancellationToken);
    }
}
