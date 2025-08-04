using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SFMSSolution.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Infrastructure.Database.Configurations
{
    public class BannerConfiguration : IEntityTypeConfiguration<Banner>
    {
        public void Configure(EntityTypeBuilder<Banner> builder)
        {
            builder.ToTable("Banners");

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Title)
                   .IsRequired()
                   .HasMaxLength(255);

            builder.Property(b => b.Description)
                   .HasMaxLength(1000);

            builder.Property(b => b.IsActive)
                   .HasDefaultValue(true);

            builder.Property(b => b.OwnerId)
                   .IsRequired();

            builder.HasOne(b => b.Owner)
                   .WithMany()
                   .HasForeignKey(b => b.OwnerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(b => b.Images)
                   .WithOne(i => i.Banner)
                   .HasForeignKey(i => i.BannerId)
                   .OnDelete(DeleteBehavior.Cascade);

            // BaseEntity fields
            builder.Property(b => b.CreatedDate)
                   .HasColumnType("datetime(6)")
                   .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

            builder.Property(b => b.CreatedBy)
                   .IsRequired(false);

            builder.Property(b => b.UpdatedDate)
                   .HasColumnType("datetime(6)")
                   .IsRequired(false);

            builder.Property(b => b.UpdatedBy)
                   .IsRequired(false);
        }
    }
}
