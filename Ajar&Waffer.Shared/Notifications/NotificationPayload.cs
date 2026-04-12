namespace Ajar_Waffer.Shared.Notifications
{
    public record NotificationPayload(
        string Title,
        string Body,
        Dictionary<string, string> Data);
}
