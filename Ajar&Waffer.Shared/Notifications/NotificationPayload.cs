namespace Ajar_Waffer.Shared.Notifications
{
    public record NotificationPayload(
     string Title,
     string Body,
     string Type,
     string SubType,
     string? EntityId = null);
}
