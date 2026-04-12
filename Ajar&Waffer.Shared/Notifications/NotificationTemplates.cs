using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.Notifications
{
    public static class NotificationTemplates
    {
        // ── Chat ──────────────────────────────────────────────────
        public static NotificationPayload NewTextMessage(
            string senderName, string content, string messageId) => new(
            Title: senderName,
            Body: content.Length > 60 ? content[..60] + "..." : content,
            Data: new()
            {
                ["type"] = "chat_message",
                ["subType"] = "text",
                ["messageId"] = messageId
            });

        public static NotificationPayload NewLocationMessage(
            string senderName, string messageId) => new(
            Title: senderName,
            Body: "شارك موقعه معك",
            Data: new()
            {
                ["type"] = "chat_message",
                ["subType"] = "location",
                ["messageId"] = messageId
            });

        public static NotificationPayload NewImageMessage(
            string senderName, string messageId) => new(
            Title: senderName,
            Body: "أرسل صورة",
            Data: new()
            {
                ["type"] = "chat_message",
                ["subType"] = "image",
                ["messageId"] = messageId
            });

        // Orders
        public static NotificationPayload NewRentalRequest(
            string renteeName, string itemName, string requestId) => new(
            Title: "طلب استئجار جديد",
            Body: $"طلب {renteeName} استئجار {itemName}",
            Data: new()
            {
                ["type"] = "rental",
                ["subType"] = "new_request",
                ["requestId"] = requestId
            });

        public static NotificationPayload RequestAccepted(
            string itemName, string requestId) => new(
            Title: "تم قبول طلبك",
            Body: $"تم قبول طلب استئجارك للعنصر '{itemName}'",
            Data: new()
            {
                ["type"] = "rental",
                ["subType"] = "accepted",
                ["requestId"] = requestId
            });

        public static NotificationPayload RequestDeclined(
            string itemName, string requestId) => new(
            Title: "تم رفض طلبك",
            Body: $"تم رفض طلب استئجارك للعنصر '{itemName}'",
            Data: new()
            {
                ["type"] = "rental",
                ["subType"] = "declined",
                ["requestId"] = requestId
            });

        public static NotificationPayload RequestAutoRejected(
            string itemName, string requestId) => new(
            Title: "طلبك لم يعد متاحاً",
            Body: $"تم حجز '{itemName}' من شخص آخر في نفس الفترة",
            Data: new()
            {
                ["type"] = "rental",
                ["subType"] = "auto_rejected",
                ["requestId"] = requestId
            });

        public static NotificationPayload RentalCompleted(
            string itemName, string requestId, bool isOwner) => new(
            Title: "انتهت فترة الإيجار",
            Body: isOwner
                ? $"انتهت فترة استئجار '{itemName}'. يمكنك إعادة عرضه الآن!"
                : $"انتهت فترة استئجارك لـ '{itemName}'. نتمنى تجربة ممتازة!",
            Data: new()
            {
                ["type"] = "rental",
                ["subType"] = "completed",
                ["requestId"] = requestId
            });

        // تقدر تضيف أي template تاني هنا
    }
}
