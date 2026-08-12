using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pos.BranchService.Domain.Constants;
using Pos.BranchService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Infrastructure.Persistence.Context.DbConfigurations
{
    public class PosTerminalConfiguration : IEntityTypeConfiguration<PosTerminal>
    {
        public void Configure(EntityTypeBuilder<PosTerminal> builder)
        {
            builder.ToTable("PosTerminals", "branch");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TenantId)
                .IsRequired();

            builder.Property(x => x.BranchId)
                .IsRequired();

            builder.Property(x => x.Name)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.DeviceCode)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(x => x.Status)
                .HasMaxLength(30)
                .HasDefaultValue(PosTerminalStatuses.Active)
                .IsRequired();

            builder.Property(x => x.LastActiveAt)
                .IsRequired(false);

            builder.HasIndex(x => x.TenantId);

            builder.HasIndex(x => x.BranchId);

            builder.HasIndex(x => new { x.TenantId, x.DeviceCode })
                .IsUnique();
        }
    }
}
