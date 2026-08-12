using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pos.BranchService.Domain.Constants;
using Pos.BranchService.Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pos.BranchService.Infrastructure.Persistence.Context.DbConfigurations
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.ToTable("Branches", "branch");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TenantId)
                .IsRequired();

            builder.Property(x => x.Code)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.NameAr)
                .HasMaxLength(150)
                .IsRequired(false);

            builder.Property(x => x.NameEn)
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(x => x.Address)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(x => x.City)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(x => x.Phone)
                .HasMaxLength(30)
                .IsRequired(false);

            builder.Property(x => x.IsMain)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(x => x.Status)
                .HasMaxLength(30)
                .HasDefaultValue(BranchStatuses.Active)
                .IsRequired();

            builder.Property(x => x.ReceiptHeader)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(x => x.AllowNegativeStock)
                .HasDefaultValue(false)
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.UpdatedAt)
                .IsRequired(false);

            builder.HasIndex(x => x.TenantId);

            builder.HasIndex(x => new { x.TenantId, x.Code })
                .IsUnique();

            builder.HasIndex(x => new { x.TenantId, x.IsMain });
        }
    }
}
