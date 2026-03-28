using Ajar_Waffer.Domain.Entities.IdentityModule;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Persistence.Data.Configurations
{
    public class ExternalLoginConfiguration : IEntityTypeConfiguration<ExternalLogin>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<ExternalLogin> builder)
        {
            builder.HasKey(e => e.Id);

            
            builder.HasIndex(e => new { e.Provider, e.ProviderUserId })
                   .IsUnique();

            builder.Property(e => e.Provider).HasMaxLength(50).IsRequired();
            builder.Property(e => e.ProviderUserId).HasMaxLength(256).IsRequired();

            builder.HasOne(e => e.User)
                   .WithMany(u => u.ExternalLogins)
                   .HasForeignKey(e => e.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
