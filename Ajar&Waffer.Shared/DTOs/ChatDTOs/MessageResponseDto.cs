namespace Ajar_Waffer.Shared.DTOs.ChatDTOs
{
    public class MessageResponseDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = null!;
        public int Type { get; set; }
        public string SenderId { get; set; } = null!;
        public string SenderName { get; set; } = null!;
        public string ReceiverId { get; set; } = null!;
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
    }
}
