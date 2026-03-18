using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.IdentityDTOs
{
    public class AddressAndPhoneNumberDTO
    {
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? Governorate { get; set; }
        [Phone]
        public string? PhoneNumber { get; set; }
    }
}
