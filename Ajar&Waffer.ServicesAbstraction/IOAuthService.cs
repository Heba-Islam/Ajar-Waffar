using Ajar_Waffer.Shared.DTOs.IdentityDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IOAuthService
    {
        Task<OAuthUserInfoDTO> ValidateAndGetUserInfoAsync(string provider, string accessToken);
    }
}
