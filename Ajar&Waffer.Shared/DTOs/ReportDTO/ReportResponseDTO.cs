using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.ReportDTO
{
    public class ReportResponseDTO
    {
        public int Id { get; init; }
        public string? Type { get; init; }
        public string? Description { get; init; }
        public string? AuthorId { get; init; }
        public string? AuthorName { get; init; }
        public string? AuthorImageUrl { get; init; }
        public string? AuthorImagePublicId { get; init; }
        public IEnumerable<string>? AttachmentUrls { get; init; }= default!;
        public DateTime CreatedAt { get; init; }
        public string? ReportedUserId { get; init; }
        public string? ReportedUserName { get; init; }
        public string? ReportedUserImageUrl { get; init; }
        public string? ReportedUserImagePublicId { get; init; }
        public string? ReportedUserEmail { get; init; }

    }
}
