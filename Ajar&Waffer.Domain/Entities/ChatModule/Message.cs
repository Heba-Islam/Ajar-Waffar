using Ajar_Waffer.Domain.Entities.IdentityModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.ChatModule
{
    public class Message: BaseEntity<int>
    {

        public MessageType Type { get; set; } = MessageType.Text;
        public string? Content { get; set; } 

        // Location
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? Address { get; set; }

        // Image
        public string? ImageUrl { get; set; }

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool IsRead { get; set; } = false;

        public string SenderId { get; set; } = null!;
        public ApplicationUser Sender { get; set; } = null!;

        public string ReceiverId { get; set; } =null!;
        public ApplicationUser Receiver { get; set; } = null!;
    }
}
