using Ajar_Waffer.Domain.Entities.IdentityModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.NotificationModule
{
    public class UserNotification : BaseEntity<int>
    {
        public string Title { get; set; } = null!;
        public string Body { get; set; } = null!;
        public string Type { get; set; } = null!; // "chat_message" | "rental" | "order"
        public string SubType { get; set; } = null!; // "accepted" | "declined" | ...
        public string? EntityId { get; set; }          // requestId أو orderId أو messageId
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
    }
}
