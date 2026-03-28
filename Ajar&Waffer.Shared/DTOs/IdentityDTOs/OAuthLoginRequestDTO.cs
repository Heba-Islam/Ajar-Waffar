using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.IdentityDTOs
{
    public record OAuthLoginRequestDTO(
        string Provider,
        string AccessToken
    );
}
