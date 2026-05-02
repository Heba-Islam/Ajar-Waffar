using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.DTOs.IdentityDTOs;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class OAuthService : IOAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<OAuthService> _logger;

        public OAuthService(HttpClient httpClient, ILogger<OAuthService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<OAuthUserInfoDTO> ValidateAndGetUserInfoAsync(string provider, string accessToken)
        {
            return provider.ToLower() switch
            {
                "google" => await GetGoogleUserInfoAsync(accessToken),
                "facebook" => await GetFacebookUserInfoAsync(accessToken),
                _ => throw new ArgumentException($"Provider '{provider}' غير مدعوم")
            };
        }

        // ─── Google ───────────────────────────────────────────────────────────
        private async Task<OAuthUserInfoDTO> GetGoogleUserInfoAsync(string accessToken)
        {
            var response = await _httpClient.GetAsync(
                $"https://www.googleapis.com/oauth2/v3/userinfo?access_token={accessToken}");

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Google token validation failed: {Status}", response.StatusCode);
                throw new HttpRequestException("Google access token غير صالح أو منتهي");
            }

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();

            var email = json.GetProperty("email").GetString()!;

            // 1️⃣ حاول تجيبهم جاهزين
            var firstName = json.TryGetProperty("given_name", out var gn) ? gn.GetString() : null;
            var lastName = json.TryGetProperty("family_name", out var fn) ? fn.GetString() : null;

            // 2️⃣ fallback على name
            if (string.IsNullOrWhiteSpace(firstName))
            {
                var fullName = json.TryGetProperty("name", out var name) ? name.GetString() ?? "" : "";
                var parts = fullName.Split(' ', 2);

                firstName = parts.Length > 0 ? parts[0] : null;
                lastName = parts.Length > 1 ? parts[1] : null;
            }

            // 3️⃣ fallback على الإيميل
            if (string.IsNullOrWhiteSpace(firstName))
            {
                var emailPrefix = email.Split('@')[0];
                firstName = emailPrefix;
            }

            if (string.IsNullOrWhiteSpace(lastName))
            {
                lastName = "-"; // أو "" أو Default Value زي "User"
            }

            return new OAuthUserInfoDTO(
                ProviderUserId: json.GetProperty("sub").GetString()!,
                Email: email,
                FirstName: firstName!,
                LastName: lastName!,
                ImageUrl: json.TryGetProperty("picture", out var pic) ? pic.GetString() : null
            );
        }

        // ─── Facebook ─────────────────────────────────────────────────────────
        private async Task<OAuthUserInfoDTO> GetFacebookUserInfoAsync(string accessToken)
        {
            var response = await _httpClient.GetAsync(
                $"https://graph.facebook.com/me?fields=id,first_name,last_name,email,picture.type(large)&access_token={accessToken}");

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Facebook token validation failed: {Status}", response.StatusCode);
                throw new HttpRequestException("Facebook access token غير صالح أو منتهي");
            }

            var json = await response.Content.ReadFromJsonAsync<JsonElement>();

            string? pictureUrl = null;
            if (json.TryGetProperty("picture", out var pic) &&
                pic.TryGetProperty("data", out var picData))
            {
                pictureUrl = picData.TryGetProperty("url", out var url) ? url.GetString() : null;
            }

            return new OAuthUserInfoDTO(
                ProviderUserId: json.GetProperty("id").GetString()!,
                Email: json.GetProperty("email").GetString()!,
                FirstName: json.TryGetProperty("first_name", out var fn) ? fn.GetString() ?? "" : "",
                LastName: json.TryGetProperty("last_name", out var ln) ? ln.GetString() ?? "" : "",
                ImageUrl: pictureUrl
            );
        }
    
    }
}
