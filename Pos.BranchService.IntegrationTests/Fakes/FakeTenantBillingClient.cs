using Pos.BranchService.Application.Features.Branches.DTOS;
using Pos.BranchService.Application.Interfaces.Clients;
using Pos.BranchService.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.IntegrationTests.Fakes
{
    public class FakeTenantBillingClient : ITenantBillingClient
    {
        public bool ShouldFailIncrease { get; set; }

        public bool ShouldFailDecrease { get; set; }

        public int IncreaseCallCount { get; private set; }

        public int DecreaseCallCount { get; private set; }

        public Task<Result<IncreaseBranchUsageResult>> IncreaseBranchUsageAsync(
            IncreaseBranchUsageRequest request,
            CancellationToken cancellationToken)
        {
            IncreaseCallCount++;

            if (ShouldFailIncrease)
            {
                return Task.FromResult(
                    Result<IncreaseBranchUsageResult>.Failure(
                        "Maximum branch limit reached."));
            }

            return Task.FromResult(
                Result<IncreaseBranchUsageResult>.Success(
                    new IncreaseBranchUsageResult
                    {
                        TenantId = request.TenantId,
                        UsedBranches = 1,
                        MaxBranches = 5
                    }));
        }

        public Task<Result<DecreaseBranchUsageResult>> DecreaseBranchUsageAsync(
            DecreaseBranchUsageRequest request,
            CancellationToken cancellationToken)
        {
            DecreaseCallCount++;

            if (ShouldFailDecrease)
            {
                return Task.FromResult(
                    Result<DecreaseBranchUsageResult>.Failure(
                        "Failed to decrease branch usage."));
            }

            return Task.FromResult(
                Result<DecreaseBranchUsageResult>.Success(
                    new DecreaseBranchUsageResult
                    {
                        TenantId = request.TenantId,
                        UsedBranches = 0
                    }));
        }
    }
}
