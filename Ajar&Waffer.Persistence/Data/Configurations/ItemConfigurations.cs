using Ajar_Waffer.Domain.Entities.ItemModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Persistence.Data.Configurations
{
    public class ItemConfigurations : IEntityTypeConfiguration<Item>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Item> builder)
        {
            builder.Property(i => i.Name)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(i => i.Description)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(i => i.Price)
                .HasPrecision(18, 2);

            builder.Property(i => i.Insurance)
                   .HasPrecision(18, 2);

            builder.Property(i => i.AverageRate)
                   .HasPrecision(3, 2);

            builder.Property(i => i.Condition)
                .HasConversion<string>(); 

            builder.Property(i => i.RentUnit)
                .HasConversion<string>();

            //1 Item has 1 Owner, 1 Owner can have many Items
            builder.HasOne(i => i.Owner)
                .WithMany()
                .HasForeignKey(i => i.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            //1 Item belongs to 1 category, 1 Category can have multiple Items
            builder.HasOne(i => i.Category)
                .WithMany(c=> c.Items)
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
