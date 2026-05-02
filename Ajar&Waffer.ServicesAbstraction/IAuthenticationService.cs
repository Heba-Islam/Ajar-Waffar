using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IAuthenticationService
    {
        Task<Result<bool>> RegisterAsync(RegisterDTO registerDTO);
        Task<Result<bool>> VerifyEmailAsync(string email, string token);
        Task<Result<bool>> ResendVerificationEmailAsync(string email);
        Task<Result<AuthResponseDTO>> LoginAsync(LoginDTO loginDTO);
        Task<Result<bool>> ForgotPasswordAsync(ForgotPasswordRequestDTO forgotPasswordDTO);
        Task<Result<bool>>VerifyOtpAsync(VerifyOtpRequestDTO verifyOtpDTO);
        Task<Result<bool>> ResetPasswordAsync(ResetPasswordRequestDTO resetPasswordDTO);
        Task<Result<AuthResponseDTO>> OAuthLoginAsync(OAuthLoginRequestDTO request);

        #region UserService
        Task<Result<AddressAndPhoneNumberDTO>> UpdateAddressAsync(string userId, AddressAndPhoneNumberDTO dtO);
        Task<Result<AddressAndPhoneNumberDTO>> GetAddressAysnc(string userId);
        Task<Result<AuthResponseDTO>> UpdateUserAysnc(string userId, UpdateUserDTO updateUserDTO);
        Task<Result<FileUploadResultDTO>> UpdateProfileImageAysnc(string userId, IFormFile newImage);
        Task<Result<bool>> DeleteProfileImageAsync(string userId);
        Task<Result<List<AuthResponseDTO>>> GetAllUsersAsync();
        Task<Result<AuthResponseDTO>> GetUserByIdAsync(string userId);
        Task UpdateUserAverageRateAsync(string userId);


        #endregion

    }
}
