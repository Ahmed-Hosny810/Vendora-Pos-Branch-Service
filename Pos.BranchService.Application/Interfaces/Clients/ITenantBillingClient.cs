using Pos.BranchService.Application.Features.Branches.DTOS;
using Pos.BranchService.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Application.Interfaces.Clients
{
    public interface ITenantBillingClient
    {
        Task<Result<IncreaseBranchUsageResult>> IncreaseBranchUsageAsync(IncreaseBranchUsageRequest request, CancellationToken cancellationToken);
        Task<Result<DecreaseBranchUsageResult>> DecreaseBranchUsageAsync(DecreaseBranchUsageRequest request, CancellationToken cancellationToken);
    }
}
