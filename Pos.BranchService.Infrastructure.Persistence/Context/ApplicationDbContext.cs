using Microsoft.EntityFrameworkCore;
using Pos.BranchService.Domain.Models;
using Pos.BranchService.Infrastructure.Persistence.Context.DbConfigurations;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Infrastructure.Persistence.Context
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            :base(options)
        {
            
        }

        public DbSet<Branch> Branches { get; set; }
        public DbSet<BranchOperatingHour> BranchOperatingHours { get; set; }
        public DbSet<PosTerminal> PosTerminals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("branch");

            modelBuilder.ApplyConfiguration(new BranchConfiguration());
            modelBuilder.ApplyConfiguration(new BranchOperatingHourConfiguration());
            modelBuilder.ApplyConfiguration(new PosTerminalConfiguration());
        }
    }
}
