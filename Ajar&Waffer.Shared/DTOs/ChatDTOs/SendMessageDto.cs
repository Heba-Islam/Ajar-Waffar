using Microsoft.AspNetCore.Http;

namespace Ajar_Waffer.Shared.DTOs.ChatDTOs
{
    public class SendMessageDto
    {
        public string ReceiverId { get; set; } = null!;
        public int Type { get; set; }

        // Text
        public string? Content { get; set; }

        // Location
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; }

        // Image
        public IFormFile? ImageUrl { get; set; } = default!;
    }
}
