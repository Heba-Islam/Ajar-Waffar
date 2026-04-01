namespace Ajar_Waffer.Shared.DTOs.ChatDTOs
{
    public class SendLocationDto
    {
        public string ReceiverId { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string? Address { get; set; }
    }
}
