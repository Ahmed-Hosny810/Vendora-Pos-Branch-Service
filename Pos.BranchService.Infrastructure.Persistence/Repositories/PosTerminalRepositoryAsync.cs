using Microsoft.EntityFrameworkCore;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Domain.Constants;
using Pos.BranchService.Domain.Models;
using Pos.BranchService.Infrastructure.Persistence.Context;


namespace Pos.BranchService.Infrastructure.Persistence.Repositories
{
    public class PosTerminalRepositoryAsync : GenericRepositoryAsync<PosTerminal, Guid>, IPosTerminalRepositoryAsync
    {
        private readonly ApplicationDbContext _context;

        public PosTerminalRepositoryAsync(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<PosTerminal>> GetByBranchIdAsync(
           Guid tenantId,
           Guid branchId,
           CancellationToken cancellationToken)
        {
            return await _context.PosTerminals
                .Where(x => x.TenantId == tenantId && x.BranchId == branchId)
                .OrderBy(x => x.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<PosTerminal>> GetActiveByBranchIdAsync(Guid tenantId,Guid branchId,
            CancellationToken cancellationToken)
        {
            return await _context.PosTerminals
                .Where(x =>
                    x.TenantId == tenantId &&x.BranchId == branchId &&
                    x.Status == PosTerminalStatuses.Active)
                .OrderBy(x => x.Name)
                .ToListAsync(cancellationToken);
        }

        public async Task<PosTerminal?> GetByIdAndTenantIdAsync(
            Guid tenantId,
            Guid terminalId,
            CancellationToken cancellationToken)
        {
            return await _context.PosTerminals
                .FirstOrDefaultAsync(
                    x => x.TenantId == tenantId && x.Id == terminalId,
                    cancellationToken);
        }

        public async Task<PosTerminal?> GetByIdBranchIdAndTenantIdAsync(
            Guid tenantId,
            Guid branchId,
            Guid terminalId,
            CancellationToken cancellationToken)
        {
            return await _context.PosTerminals
                .FirstOrDefaultAsync(x =>x.TenantId == tenantId 
                &&x.BranchId == branchId 
                &&x.Id == terminalId,
                 cancellationToken);
        }

        public async Task<PosTerminal?> GetByDeviceCodeAsync(
            Guid tenantId,
            string deviceCode,
            CancellationToken cancellationToken)
        {
            var normalizedCode = deviceCode.Trim().ToUpperInvariant();

            return await _context.PosTerminals
                .FirstOrDefaultAsync(
                    x => x.TenantId == tenantId && x.DeviceCode == normalizedCode,
                    cancellationToken);
        }

        public async Task<bool> IsDeviceCodeExistsAsync(
            Guid tenantId,
            string deviceCode,
            CancellationToken cancellationToken)
        {
            var normalizedCode = deviceCode.Trim().ToUpperInvariant();

            return await _context.PosTerminals
                .AnyAsync(
                    x => x.TenantId == tenantId && x.DeviceCode == normalizedCode,
                    cancellationToken);
        }
    }
}
