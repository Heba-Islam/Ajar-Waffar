using Microsoft.AspNetCore.Http;

namespace Ajar_Waffer.Shared.DTOs.ChatDTOs
{
    public class SendMessageDto
    {
        public string ReceiverId { get; set; } = null!;
        public string Content { get; set; } = null!;
        public int Type { get; set; } = 0; // 0=Text, 1=Location, 2=Image
    }
}
