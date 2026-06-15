
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.IdentityDTOs
{
    public class AuthResponseDTO 
    {
        
        public string Id { get; set; } = default!;
        public string FirstName { get; set; } = default!;
        public string LastName { get; set; } = default!;
        public string FullName => $"{FirstName} {LastName}";
        public string Email { get; set; } = default!;
        public string? PhoneNumber { get; set; }
        public decimal AverageRate { get; set; }
        public string? City { get; set; }
        public string? street { get; set; }
        public string? Governorate { get; set; }
        public string? ImageUrl { get ; set; }
        public string? ImagePublicId { get; set; }
        public string? Token { get; set; } = default!;
        public DateTime TokenExpirey { get; set; }

    }
}
