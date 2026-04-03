using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Persistence.Data.Configurations
{
    public class RentalRequestConfiguration : IEntityTypeConfiguration<RentalRequest>
    {
        public void Configure(EntityTypeBuilder<RentalRequest> builder)
        {
            builder.Property(r => r.rentalRequestStatus)
                .HasConversion<string>();

            builder.Property(r=> r.TotalPrice)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(r => r.Rentee)
                .WithMany()
                .HasForeignKey(r => r.RenteeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.Item)
                .WithMany()
                .HasForeignKey(r => r.ItemId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
