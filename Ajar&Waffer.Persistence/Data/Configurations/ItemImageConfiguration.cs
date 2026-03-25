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
    public class ItemImageConfiguration : IEntityTypeConfiguration<ItemImage>
    {
        public void Configure(EntityTypeBuilder<ItemImage> builder)
        {
            builder.HasOne(i => i.Item)
       .WithMany(i => i.Images)
       .HasForeignKey(i => i.ItemId)
       .OnDelete(DeleteBehavior.Cascade); // delete item → delete all its images
        }
    }
}
