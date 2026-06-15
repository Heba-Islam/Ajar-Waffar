namespace Ajar_Waffer.Shared.DTOs.ChatDTOs
{
    public class LocationResponseDto
    {
        public string UserId { get; set; } = null!;
        public string Username { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Address { get; set; }
        public DateTime SharedAt { get; set; }
    }
}
