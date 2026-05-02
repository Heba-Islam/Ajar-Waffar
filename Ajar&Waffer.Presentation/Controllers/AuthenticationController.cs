using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.DTOs.IdentityDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Presentation.Controllers
{
    public class AuthenticationController : ApiBaseController
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationController(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }

        // POST api/auth/oauth
        [HttpPost("oauth")]
        public async Task<IActionResult> OAuthLogin([FromBody] OAuthLoginRequestDTO request)
        {
            var result = await _authenticationService.OAuthLoginAsync(request);

            return result.IsSuccess
                ? Ok(result)
                : StatusCode(result.StatusCode, result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromForm] RegisterDTO registerDTO)
        {

            var result = await _authenticationService.RegisterAsync(registerDTO);
            return HandleResult(result);
        }

        [HttpGet("verify-email")]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyEmail([FromQuery]string email,[FromQuery] string token)
        {
            var result = await _authenticationService.VerifyEmailAsync(email, token);

            if (result.IsSuccess)
                return Redirect("/pages/email-verified.html");

            return Redirect($"/pages/verification-failed.html?email={Uri.EscapeDataString(email)}");
        }

        [HttpPost("resend-verification")]
        [AllowAnonymous]
        public async Task<IActionResult> ResendVerification([FromBody] ResendVerificationRequest request)
        {
            var result = await _authenticationService.ResendVerificationEmailAsync(request.Email);

            if(result.IsSuccess)
                return Redirect("/pages/email-verified.html");
            
            return Redirect($"/pages/verification-failed.html?email={Uri.EscapeDataString(request.Email)}");
        }

        public record ResendVerificationRequest(string Email);

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            //throw new Exception("Test exception for global error handling");
            var result = await _authenticationService.LoginAsync(loginDTO);
            return HandleResult(result);
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDTO forgotPasswordDTO)
        {
            var result = await _authenticationService.ForgotPasswordAsync(forgotPasswordDTO);
            return HandleResult(result);
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequestDTO verifyOtpDTO)
        {
            var result = await _authenticationService.VerifyOtpAsync(verifyOtpDTO);
            return HandleResult(result);
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequestDTO resetPasswordDTO)
        {
            var result = await _authenticationService.ResetPasswordAsync(resetPasswordDTO);
            return HandleResult(result);

        }

        [Authorize]
        [HttpPut("update-address")]
        public async Task<IActionResult> UpdateAddress([FromBody] AddressAndPhoneNumberDTO addressDTO)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var result = await _authenticationService.UpdateAddressAsync(userId, addressDTO);
            return HandleResult(result);
        }

        [Authorize]
        [HttpGet("get-address")]
        public async Task<IActionResult> GetAddress()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var result = await _authenticationService.GetAddressAysnc(userId);
            return HandleResult(result);
        }

        [Authorize]
        [HttpPut("update-profile")]
        public async Task<IActionResult> UpdateUser([FromForm] UpdateUserDTO updateUserDTO)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var result = await _authenticationService.UpdateUserAysnc(userId, updateUserDTO);
            return HandleResult(result);
        }

        [Authorize]
        [HttpGet("GetAllUsers")]
        public async Task<IActionResult> GetAllUsers()
        {
            var result = await _authenticationService.GetAllUsersAsync();
            return HandleResult(result);
        }

        [Authorize]
        [HttpGet("GetUserById/{userId}")]
        public async Task<IActionResult> GetUserById(string userId)
        {
            var result = await _authenticationService.GetUserByIdAsync(userId);
            return HandleResult(result);
        }

        [Authorize]
        [HttpDelete("delete-profile-image")]
        public async Task<IActionResult> DeleteProfileImage()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)!.Value;
            var result = await _authenticationService.DeleteProfileImageAsync(userId);
            return HandleResult(result);
        }

    }
}
