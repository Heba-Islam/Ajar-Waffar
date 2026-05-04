using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.ReportModule
{
    public class Attachments : BaseEntity<int>
    {
        public string Url { get; set; } = default!;
        public string PublicId { get; set; } = default!;

        public int ReportId { get; set; }
        public Report Report { get; set; } = default!;
    }
}
