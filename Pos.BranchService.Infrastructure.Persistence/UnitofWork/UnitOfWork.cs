using Pos.BranchService.Application.Interfaces;
using Pos.BranchService.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Infrastructure.Persistence.UnitofWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}
