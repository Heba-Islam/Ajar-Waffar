using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.IdentityDTOs
{
    public class ResetPasswordRequestDTO
    {
        [EmailAddress]
        public string Email { get; set; } = default!;

        public string NewPassword { get; set; } = default!;
    }
}
