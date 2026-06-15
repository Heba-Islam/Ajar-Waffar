using System.ComponentModel.DataAnnotations;

namespace Ajar_Waffer.Shared.DTOs.ReviewDTOs
{
    public class AddReviewRequestDTO
    {
        [Required]
        public ReviewType ReviewType { get; set; }

        // لازم يبعت ItemId دايماً (even لو review على owner — عشان نتحقق من الـ Order)
        [Required]
        public int ItemId { get; set; }

        // مطلوب بس لو ReviewType = RenterToOwner أو OwnerToRenter
        public string? ReviewedUserId { get; set; }

        [Required, MaxLength(1000)]
        public string ReviewText { get; set; } = default!;

        [Required, Range(1, 5)]
        public decimal Rate { get; set; }
    }

}
