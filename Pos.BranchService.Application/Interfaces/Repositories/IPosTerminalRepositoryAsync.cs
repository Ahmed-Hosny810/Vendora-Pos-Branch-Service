using Pos.BranchService.Domain.Models;


namespace Pos.BranchService.Application.Interfaces.Repositories
{
    public interface IPosTerminalRepositoryAsync:IGenericRepositoryAsync<PosTerminal, Guid>
    {
        Task<IReadOnlyList<PosTerminal>> GetByBranchIdAsync(
            Guid tenantId,
            Guid branchId,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<PosTerminal>> GetActiveByBranchIdAsync(
            Guid tenantId,
            Guid branchId,
            CancellationToken cancellationToken);

        Task<PosTerminal?> GetByIdAndTenantIdAsync(
            Guid tenantId,
            Guid terminalId,
            CancellationToken cancellationToken);

        Task<PosTerminal?> GetByIdBranchIdAndTenantIdAsync(
            Guid tenantId,
            Guid branchId,
            Guid terminalId,
            CancellationToken cancellationToken);

        Task<PosTerminal?> GetByDeviceCodeAsync(
            Guid tenantId,
            string deviceCode,
            CancellationToken cancellationToken);

        Task<bool> IsDeviceCodeExistsAsync(
            Guid tenantId,
            string deviceCode,
            CancellationToken cancellationToken);
    }
}
