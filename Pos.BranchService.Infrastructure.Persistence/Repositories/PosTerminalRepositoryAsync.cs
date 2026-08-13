using Pos.BranchService.Application.Interfaces.Repositories;
using Pos.BranchService.Domain.Models;
using Pos.BranchService.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Infrastructure.Persistence.Repositories
{
    public class PosTerminalRepositoryAsync : GenericRepositoryAsync<PosTerminal, Guid>, IPosTerminalRepositoryAsync
    {
        public PosTerminalRepositoryAsync(ApplicationDbContext context) : base(context)
        {
        }
    }
}
