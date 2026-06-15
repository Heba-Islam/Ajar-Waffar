namespace Ajar_Waffer.Shared.DTOs.ChatDTOs
{
    public class RegisterDeviceDto
    {
        public string FcmToken { get; set; } = null!;
        public string DevicePlatform { get; set; } = null!;
    }
}
