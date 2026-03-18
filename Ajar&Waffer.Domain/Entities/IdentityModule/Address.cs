namespace Ajar_Waffer.Domain.Entities.IdentityModule
{
    public class Address
    {
        public int Id { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? Governorate { get; set; }
        public ApplicationUser User { get; set; } = default!;
        public string UserId { get; set; } = default!; // FK

    }
}