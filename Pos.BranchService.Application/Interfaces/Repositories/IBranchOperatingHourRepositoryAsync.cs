using Pos.BranchService.Domain.Models;


namespace Pos.BranchService.Application.Interfaces.Repositories
{
    public interface IBranchOperatingHourRepositoryAsync:IGenericRepositoryAsync<BranchOperatingHour, Guid>
    {
        Task<IReadOnlyList<BranchOperatingHour>> GetByBranchIdAsync(
            Guid tenantId,
            Guid branchId,
            CancellationToken cancellationToken);

        Task<BranchOperatingHour?> GetByBranchIdAndDayAsync(
            Guid tenantId,
            Guid branchId,
            DayOfWeek dayOfWeek,
            CancellationToken cancellationToken);

        Task DeleteByBranchIdAsync(
            Guid tenantId,
            Guid branchId,
            CancellationToken cancellationToken);
    }
}
