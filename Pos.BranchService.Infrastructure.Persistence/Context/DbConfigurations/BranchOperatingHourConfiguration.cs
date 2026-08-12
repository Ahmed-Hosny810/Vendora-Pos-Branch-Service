using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pos.BranchService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Infrastructure.Persistence.Context.DbConfigurations
{
    public class BranchOperatingHourConfiguration
       : IEntityTypeConfiguration<BranchOperatingHour>
    {
        public void Configure(EntityTypeBuilder<BranchOperatingHour> builder)
        {
            builder.ToTable("BranchOperatingHours", "branch");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TenantId)
                .IsRequired();

            builder.Property(x => x.BranchId)
                .IsRequired();

            builder.Property(x => x.DayOfWeek)
                .HasConversion<byte>()
                .IsRequired();

            builder.Property(x => x.OpenTime)
                .HasColumnType("time")
                .IsRequired(false);

            builder.Property(x => x.CloseTime)
                .HasColumnType("time")
                .IsRequired(false);

            builder.Property(x => x.IsClosed)
                .HasDefaultValue(false)
                .IsRequired();

            builder.HasIndex(x => x.TenantId);

            builder.HasIndex(x => x.BranchId);

            builder.HasIndex(x => new { x.TenantId, x.BranchId, x.DayOfWeek })
                .IsUnique();
        }
    }
}
