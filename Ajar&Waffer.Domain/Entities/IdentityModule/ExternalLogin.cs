namespace Ajar_Waffer.Domain.Entities.IdentityModule
{
    public class ExternalLogin
    {
        public Guid Id { get; set; }

        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;

        /// <summary> "Google" | "Facebook" </summary>
        public string Provider { get; set; } = default!;

        /// <summary> sub من Google أو id من Facebook </summary>
        public string ProviderUserId { get; set; } = default!;

        public string? ProviderAccessToken { get; set; }
        public DateTime? TokenExpiry { get; set; }

        public DateTime LinkedAt { get; set; } = DateTime.UtcNow;
    }
}