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
    public class BannerImgConfiguration : IEntityTypeConfiguration<BannerImg>
    {
        public void Configure(EntityTypeBuilder<BannerImg> builder)
        {
            builder.ToTable("BannerImgs");

            builder.HasKey(i => i.Id);

            builder.Property(i => i.ImageUrl)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(i => i.Description)
                   .HasMaxLength(1000);

            builder.Property(i => i.BannerId)
                   .IsRequired();

            builder.HasOne(i => i.Banner)
                   .WithMany(b => b.Images)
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
