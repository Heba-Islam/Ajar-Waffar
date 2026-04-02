using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.Notifications
{
    public static class NotificationTemplates
    {
        // Chat
        public static (string Title, string Body, Dictionary<string, string> Data)
            NewMessage(string senderName, string content, string messageId) =>
            (
                Title: senderName,
                Body: content,
                Data: new() { ["type"] = "message", ["messageId"] = messageId }
            );

        public static (string Title, string Body, Dictionary<string, string> Data)
            NewLocation(string senderName, string messageId) =>
            (
                Title: senderName,
                Body: "شارك موقعه معك",
                Data: new() { ["type"] = "location", ["messageId"] = messageId }
            );
        public static (string Title, string Body, Dictionary<string, string> Data)
            NewImage(string senderName, string messageId) =>
            (
                Title: senderName,
                Body: "شارك صورة معك",
                Data: new() { ["type"] = "image", ["messageId"] = messageId }
            );

        // Orders
        public static (string Title, string Body, Dictionary<string, string> Data)
            OrderConfirmed(string orderId) =>
            (
                Title: "تم تأكيد طلبك",
                Body: "طلبك جاهز وبيتجهز دلوقتي",
                Data: new() { ["type"] = "order_confirmed", ["orderId"] = orderId }
            );

        public static (string Title, string Body, Dictionary<string, string> Data)
            OrderCancelled(string orderId) =>
            (
                Title: "تم إلغاء الطلب",
                Body: "للأسف تم إلغاء طلبك",
                Data: new() { ["type"] = "order_cancelled", ["orderId"] = orderId }
            );


        // تقدر تضيف أي template تاني هنا
    }
}
