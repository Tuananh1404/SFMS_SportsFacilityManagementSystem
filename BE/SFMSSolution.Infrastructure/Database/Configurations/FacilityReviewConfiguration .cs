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
    public class FacilityReviewConfiguration : IEntityTypeConfiguration<FacilityReview>
    {
        public void Configure(EntityTypeBuilder<FacilityReview> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Comment)
                   .HasMaxLength(1000);

            builder.Property(r => r.Rating)
                   .IsRequired();

            builder.Property(r => r.CreatedDate)
            .HasColumnType("datetime(6)")
            .HasDefaultValueSql("CURRENT_TIMESTAMP(6)");

            builder.HasOne(r => r.Facility)
                   .WithMany(f => f.Reviews)
                   .HasForeignKey(r => r.FacilityId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.Booking)
                   .WithMany()
                   .HasForeignKey(r => r.BookingId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(r => r.User)
                   .WithMany()
                   .HasForeignKey(r => r.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
