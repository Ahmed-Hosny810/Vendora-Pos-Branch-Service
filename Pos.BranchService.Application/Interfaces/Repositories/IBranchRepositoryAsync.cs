using Pos.BranchService.Domain.Models;


namespace Pos.BranchService.Application.Interfaces.Repositories
{
    public interface IBranchRepositoryAsync:IGenericRepositoryAsync<Branch, Guid>
    {
        Task<IReadOnlyList<Branch>> GetBranchsByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken);
        Task<Branch?> GetBranchByIdAndTenantIdAsync(Guid id,Guid tenantId, CancellationToken cancellationToken);
        Task<Branch?> GetBranchByCodeAsync(Guid tenantId,string branchCode, CancellationToken cancellationToken);

        Task<Branch?> GetMainBranchAsync(Guid tenantId, CancellationToken cancellationToken);
        Task<bool> IsBranchCodeExistsAsync(Guid tenantId,string branchCode, CancellationToken cancellationToken);
       
    }
}
