using Ajar_Waffer.Domain.Entities.FavoriteItemModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Persistence.Data.Configurations
{
    public class FavoriteItemConfiguration : IEntityTypeConfiguration<FavoriteItem>
    {
        public void Configure(EntityTypeBuilder<FavoriteItem> builder)
        {
            builder.HasKey(f => f.Id);

            builder.HasIndex(f => new { f.UserId, f.ItemId }).IsUnique();

            builder.HasOne(f => f.User)
                   .WithMany()
                   .HasForeignKey(f => f.UserId)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(f => f.Item)
                   .WithMany()
                   .HasForeignKey(f => f.ItemId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
