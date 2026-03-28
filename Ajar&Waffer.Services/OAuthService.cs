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

            var fullName = json.TryGetProperty("name", out var name) ? name.GetString() ?? "" : "";
            var parts = fullName.Split(' ', 2);

            return new OAuthUserInfoDTO(
                ProviderUserId: json.GetProperty("sub").GetString()!,
                Email: json.GetProperty("email").GetString()!,
                FirstName: parts.Length > 0 ? parts[0] : fullName,
                LastName: parts.Length > 1 ? parts[1] : "",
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
