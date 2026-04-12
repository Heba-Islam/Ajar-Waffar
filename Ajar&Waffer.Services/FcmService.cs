using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.Notifications;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Builder.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class FcmService : IFcmService
    {

        public async Task<Result<bool>> SendToTokenAsync(string token, NotificationPayload payload)
        {
            try
            {
                await FirebaseMessaging.DefaultInstance.SendAsync(
                    BuildMessage(token, payload));

                return Result<bool>.Success(true, "تم الإرسال", "Sent");
            }
            catch (FirebaseMessagingException ex)
                when (ex.MessagingErrorCode is
                      MessagingErrorCode.Unregistered or
                      MessagingErrorCode.InvalidArgument)
            {
                return Result<bool>.Failure(
                    [Error.Validation(ErrorCodes.InvalidFcmToken,
                    "رمز منتهي", "Invalid token")],
                    "رمز منتهي", "Invalid FCM token", 400);
            }
        }

        // بعت لكل الأجهزة دفعة واحدة — أسرع بكتير من loop
        public async Task SendToMultipleTokensAsync(IEnumerable<string> tokens, NotificationPayload payload)
        {
            var tokenList = tokens.ToList();
            if (!tokenList.Any()) return;

            // Firebase بيسمح بـ 500 token في request واحد
            var batches = tokenList.Chunk(500);

            foreach (var batch in batches)
            {
                var multicast = new MulticastMessage
                {
                    Tokens = batch.ToList(),
                    Notification = new Notification
                    {
                        Title = payload.Title,
                        Body = payload.Body
                    },
                    Data = payload.Data,
                    Android = new AndroidConfig
                    {
                        Priority = Priority.High,
                        Notification = new AndroidNotification
                        {
                            Sound = "default",
                            ClickAction = "FLUTTER_NOTIFICATION_CLICK"
                        }
                    },
                    Apns = new ApnsConfig
                    {
                        Aps = new Aps { Sound = "default", Badge = 1 }
                    }
                };

                var response = await FirebaseMessaging.DefaultInstance
                    .SendEachForMulticastAsync(multicast);

                // تنظيف الـ tokens المنتهية تلقائياً
                CleanInvalidTokens(batch, response);
            }
        }

        public void CleanInvalidTokens(string[] tokens, BatchResponse response)
        {
            var invalidTokens = response.Responses
                .Select((r, i) => new { r, token = tokens[i] })
                .Where(x => !x.r.IsSuccess &&
                            x.r.Exception?.MessagingErrorCode is
                            MessagingErrorCode.Unregistered or
                            MessagingErrorCode.InvalidArgument)
                .Select(x => x.token)
                .ToList();

            // سجّل الـ tokens المنتهية — هتتمسح في الـ DeviceService
            if (invalidTokens.Any())
                InvalidTokensDetected?.Invoke(invalidTokens);
        }

        public event Action<List<string>>? InvalidTokensDetected;

        private static FirebaseAdmin.Messaging.Message BuildMessage(string token, NotificationPayload payload) =>
            new()
            {
                Token = token,
                Notification = new Notification { Title = payload.Title, Body = payload.Body },
                Data = payload.Data,
                Android = new AndroidConfig
                {
                    Priority = Priority.High,
                    Notification = new AndroidNotification
                    {
                        Sound = "default",
                        ClickAction = "FLUTTER_NOTIFICATION_CLICK"
                    }
                },
                Apns = new ApnsConfig
                {
                    Aps = new Aps { Sound = "default", Badge = 1 }
                }
            };
    }
}
