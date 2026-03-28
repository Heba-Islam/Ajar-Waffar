using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.IdentityDTOs
{
    public record OAuthUserInfoDTO(
        string ProviderUserId,
        string Email,
        string FirstName,
        string LastName,
        string? ImageUrl
    );
}
