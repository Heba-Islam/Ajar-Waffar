using Ajar_Waffer.Domain.Entities.ReportModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Persistence.Data.Configurations
{
    public class ReportConfiguration : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(r => r.Type)
                .IsRequired()
                .HasConversion<string>();

            

            builder.Property(r => r.CreatedAt)
                .IsRequired();

            // string FK to AspNetUsers (IdentityUser PK)
            builder.Property(r => r.ReporterId)
                .IsRequired()
                .HasMaxLength(450);

            builder.Property(r => r.ReportedUserId)
                .IsRequired()
                .HasMaxLength(450);

            // Restrict delete so reports survive user deletion
            builder.HasOne(r => r.Reporter)
                .WithMany()
                .HasForeignKey(r => r.ReporterId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(r => r.ReportedUser)
                .WithMany()
                .HasForeignKey(r => r.ReportedUserId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}
