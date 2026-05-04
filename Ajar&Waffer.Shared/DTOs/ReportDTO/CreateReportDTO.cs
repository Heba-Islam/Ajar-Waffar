using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.ReportDTO
{
    public class CreateReportDTO
    {
        public string Description { get; init; } = null!;
        public string Type { get; init; } = null!;
        public IEnumerable<IFormFile>? Attachment { get; init; }
        public string ReportedUserId { get; init; } = null!;

    }
}
