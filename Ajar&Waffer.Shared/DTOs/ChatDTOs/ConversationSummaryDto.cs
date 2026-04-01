using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.ChatDTOs
{
    public class ConversationSummaryDto
    {
        public string UserId { get; set; } = null!;
        public string Username { get; set; } = null!;
        public string? ProfileImage { get; set; }
        public string LastMessageContent { get; set; } = null!;
        public int LastMessageType { get; set; }
        public DateTime LastMessageAt { get; set; }
        public int UnreadCount { get; set; }
    }
}
