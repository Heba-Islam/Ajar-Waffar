using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.IdentityDTOs
{
    public class FileUploadResultDTO
    {
        public string? Url { get; set; } = default!;
        public string? PublicId { get; set; } = default!;
    }
}
