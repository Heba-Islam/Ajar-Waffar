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
        // Services/Notifications/FcmService.cs
        public async Task<List<string>> SendToMultipleAsync(IEnumerable<string> tokens, NotificationPayload payload)
        {
            var invalidTokens = new List<string>();
            var tokenList = tokens.ToList();
            if (!tokenList.Any()) return invalidTokens;

            // بنبني الـ data dict من الـ payload
            var data = new Dictionary<string, string>
            {
                ["type"] = payload.Type,
                ["subType"] = payload.SubType,
            };
            if (payload.EntityId is not null)
                data["entityId"] = payload.EntityId;

            foreach (var batch in tokenList.Chunk(500))
            {
                var multicast = new MulticastMessage
                {
                    Tokens = batch.ToList(),
                    Notification = new Notification
                    {
                        Title = payload.Title,
                        Body = payload.Body
                    },
                    Data = data,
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

                var failed = response.Responses
                    .Select((r, i) => new { r, token = batch[i] })
                    .Where(x => !x.r.IsSuccess &&
                                x.r.Exception?.MessagingErrorCode is
                                MessagingErrorCode.Unregistered or
                                MessagingErrorCode.InvalidArgument)
                    .Select(x => x.token);

                invalidTokens.AddRange(failed);
            }

            return invalidTokens;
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
                //Token = token,
                //Notification = new Notification { Title = payload.Title, Body = payload.Body },
                //Data = payload.Data,
                //Android = new AndroidConfig
                //{
                //    Priority = Priority.High,
                //    Notification = new AndroidNotification
                //    {
                //        Sound = "default",
                //        ClickAction = "FLUTTER_NOTIFICATION_CLICK"
                //    }
                //},
                //Apns = new ApnsConfig
                //{
                //    Aps = new Aps { Sound = "default", Badge = 1 }
                //}
                Token = token,
                Notification = new Notification
                {
                    Title = payload.Title,
                    Body = payload.Body
                },
                Data = new Dictionary<string, string>
                {
                    ["type"] = payload.Type,
                    ["subType"] = payload.SubType,
                    ["entityId"] = payload
                    .EntityId ?? string.Empty
                },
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
