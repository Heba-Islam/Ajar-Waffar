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
        public static NotificationPayload NewMessage(
            string senderName, string content, string messageId) => new(
            Title: senderName,
            Body: content.Length > 60 ? content[..60] + "..." : content,
            Type: "chat_message",
            SubType: "text",
            EntityId: messageId);

        public static NotificationPayload NewLocation(
            string senderName, string messageId) => new(
            Title: senderName,
            Body: "شارك موقعه معك",
            Type: "chat_message",
            SubType: "location",
            EntityId: messageId);

        public static NotificationPayload NewImage(
            string senderName, string messageId) => new(
            Title: senderName,
            Body: "أرسل صورة",
            Type: "chat_message",
            SubType: "image",
            EntityId: messageId);

        // ── Rental ────────────────────────────────────────────────
        public static NotificationPayload NewRentalRequest(
            string renteeName, string itemName, string requestId) => new(
            Title: "طلب استئجار جديد",
            Body: $"طلب {renteeName} استئجار {itemName}",
            Type: "rental",
            SubType: "new_request",
            EntityId: requestId);

        public static NotificationPayload RequestAccepted(
            string itemName, string requestId) => new(
            Title: "تم قبول طلبك",
            Body: $"تم قبول طلب استئجارك لـ '{itemName}'",
            Type: "rental",
            SubType: "accepted",
            EntityId: requestId);

        public static NotificationPayload RequestDeclined(
            string itemName, string requestId) => new(
            Title: "تم رفض طلبك",
            Body: $"تم رفض طلب استئجارك لـ '{itemName}'",
            Type: "rental",
            SubType: "declined",
            EntityId: requestId);

        public static NotificationPayload RequestAutoRejected(
            string itemName, string requestId) => new(
            Title: "طلبك لم يعد متاحاً",
            Body: $"تم حجز '{itemName}' من شخص آخر في نفس الفترة",
            Type: "rental",
            SubType: "auto_rejected",
            EntityId: requestId);

        public static NotificationPayload RentalCompleted(
            string itemName, string requestId, bool isOwner) => new(
            Title: "انتهت فترة الإيجار",
            Body: isOwner
                      ? $"انتهت فترة استئجار '{itemName}'. يمكنك إعادة عرضه الآن!"
                      : $"انتهت فترة استئجارك لـ '{itemName}'. نتمنى تجربة ممتازة!",
            Type: "rental",
            SubType: "completed",
            EntityId: requestId);

        // ── Orders ────────────────────────────────────────────────
        public static NotificationPayload OrderConfirmed(string orderId) => new(
            Title: "تم تأكيد طلبك",
            Body: "طلبك جاهز وبيتجهز دلوقتي",
            Type: "order",
            SubType: "confirmed",
            EntityId: orderId);

        public static NotificationPayload OrderCancelled(string orderId) => new(
            Title: "تم إلغاء الطلب",
            Body: "للأسف تم إلغاء طلبك",
            Type: "order",
            SubType: "cancelled",
            EntityId: orderId);
    }

    // تقدر تضيف أي template تاني هنا
}
