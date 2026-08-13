using Microsoft.EntityFrameworkCore;
using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Domain.Models;
using Pos.BranchService.Infrastructure.Persistence.Context;

namespace Pos.BranchService.Infrastructure.Persistence.Repositories
{
    public class BranchRepositoryAsync : GenericRepositoryAsync<Branch, Guid>, IBranchRepositoryAsync
    {
        private readonly ApplicationDbContext _context;

        public BranchRepositoryAsync(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Branch?> GetBranchByCodeAsync(Guid tenantId, string branchCode, CancellationToken cancellationToken)
        {
            return await _context.Branches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.TenantId == tenantId && b.Code == branchCode, cancellationToken);
        }

        public async Task<Branch?> GetBranchByIdAndTenantIdAsync(Guid id, Guid tenantId, CancellationToken cancellationToken)
        {
            return await _context.Branches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == id && b.TenantId == tenantId, cancellationToken);
        }

        public async Task<IReadOnlyList<Branch>> GetBranchsByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            return await _context.Branches
                .AsNoTracking()
                .Where(b => b.TenantId == tenantId)
                .OrderByDescending(x => x.IsMain)
                .ThenBy(x => x.NameEn)
                .ToListAsync(cancellationToken);
        }

        public async Task<Branch?> GetMainBranchAsync(Guid tenantId, CancellationToken cancellationToken)
        {
            return await _context.Branches
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.TenantId == tenantId && b.IsMain, cancellationToken);
        }

        public async Task<bool> IsBranchCodeExistsAsync(Guid tenantId, string branchCode, CancellationToken cancellationToken)
        {
            return await _context.Branches
                .AsNoTracking()
                .AnyAsync(b => b.TenantId == tenantId && b.Code == branchCode,cancellationToken);
        }

        
    }
}
