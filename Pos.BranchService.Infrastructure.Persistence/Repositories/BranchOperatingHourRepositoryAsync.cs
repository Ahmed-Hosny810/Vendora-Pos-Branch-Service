using Microsoft.EntityFrameworkCore;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Domain.Models;
using Pos.BranchService.Infrastructure.Persistence.Context;

namespace Pos.BranchService.Infrastructure.Persistence.Repositories
{
    public class BranchOperatingHourRepositoryAsync : GenericRepositoryAsync<BranchOperatingHour, Guid>, IBranchOperatingHourRepositoryAsync
    {
        private readonly ApplicationDbContext _context;

        public BranchOperatingHourRepositoryAsync(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<BranchOperatingHour>> GetByBranchIdAsync(
           Guid tenantId,
           Guid branchId,
           CancellationToken cancellationToken)
        {
            return await _context.BranchOperatingHours
                .Where(x => x.TenantId == tenantId && x.BranchId == branchId)
                .OrderBy(x => x.DayOfWeek)
                .ToListAsync(cancellationToken);
        }

        public async Task<BranchOperatingHour?> GetByBranchIdAndDayAsync(
            Guid tenantId,
            Guid branchId,
            DayOfWeek dayOfWeek,
            CancellationToken cancellationToken)
        {
            return await _context.BranchOperatingHours
                .FirstOrDefaultAsync(
                    x =>
                        x.TenantId == tenantId &&
                        x.BranchId == branchId &&
                        x.DayOfWeek == dayOfWeek,
                    cancellationToken);
        }

        public async Task DeleteByBranchIdAsync(
            Guid tenantId,
            Guid branchId,
            CancellationToken cancellationToken)
        {
            var operatingHours = await _context.BranchOperatingHours
                .Where(x => x.TenantId == tenantId && x.BranchId == branchId)
                .ToListAsync(cancellationToken);

            _context.BranchOperatingHours.RemoveRange(operatingHours);
        }
    }
}
