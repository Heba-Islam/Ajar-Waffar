using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.ReviewDTOs
{
    public class ReviewResponseDTO
    {
        public int Id { get; set; }
        public string ReviewText { get; set; } = default!;
        public decimal Rate { get; set; }
        public DateTime CreateAt { get; set; }
        public ReviewType ReviewType { get; set; }
        public string AuthorId { get; set; } = default!;
        public string AuthorName { get; set; } = default!;
        public string? AuthorImageUrl { get; set; }
        public string? ReviewedUserId { get; set; }
        public string? ReviewedUserName { get; set; }

    }

}
