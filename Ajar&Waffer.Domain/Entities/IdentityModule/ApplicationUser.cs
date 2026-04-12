
using Ajar_Waffer.Domain.Entities.ChatModule;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.IdentityModule
{
    public class ApplicationUser : IdentityUser 
    {
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string FullName => $"{FirstName} {LastName}";
        public Decimal AverageRate { get; set; } = 0;
        public Address? Address { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
        public bool IsEmailConfirmed { get; set; } = false;

        public string? ImageUrl { get ; set; }
        public string? ImagePublicId { get; set; }

        #region ExternalLogin
        public ICollection<ExternalLogin> ExternalLogins { get; set; } = new List<ExternalLogin>();
        #endregion

        #region Chat
        public ICollection<Message> SentMessages { get; set; } = new List<Message>();
        public ICollection<Message> ReceivedMessages { get; set; } = new List<Message>();
        //public ICollection<UserLocation> Locations { get; set; } = new List<UserLocation>();

        #endregion

    }
}
