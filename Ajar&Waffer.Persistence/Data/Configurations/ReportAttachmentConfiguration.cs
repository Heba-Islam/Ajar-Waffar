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
    public class ReportAttachmentConfiguration : IEntityTypeConfiguration<Attachments>
    {
        public void Configure(EntityTypeBuilder<Attachments> builder)
        {
            builder.HasOne(a => a.Report)
                   .WithMany(r => r.Attachments)
                   .HasForeignKey(a => a.ReportId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
