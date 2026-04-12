using Ajar_Waffer.Domain.Entities.IdentityModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.NotificationModule
{
    public class UserDevice:BaseEntity<int>
    {
        public string FcmToken { get; set; } = null!;
        public string DevicePlatform { get; set; } = null!; // "android" | "ios"
        public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;
        public DateTime LastSeenAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public string UserId { get; set; } = null!;
        public ApplicationUser User { get; set; } = null!;
    }
}
