using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.CommonResult;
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
        public FcmService()
        {
            if (FirebaseApp.DefaultInstance is null)
            {
                var path = Path.Combine(Directory.GetCurrentDirectory(), "Firebase", "ajarwaffar-firebase-adminsdk-fbsvc-ee1aa538b5.json");

                FirebaseApp.Create(new AppOptions
                {
                    Credential = GoogleCredential.FromFile(path)
                });
            }
        }

        public async Task<Result<bool>> SendAsync(
            string fcmToken, string title, string body,
            Dictionary<string, string>? data = null)
        {
            try
            {
                var message = new Message
                {
                    Token = fcmToken,
                    Notification = new Notification { Title = title, Body = body },
                    Data = data ?? [],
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

                await FirebaseMessaging.DefaultInstance.SendAsync(message);

                return Result<bool>.Success(
                    true,
                    "تم إرسال الإشعار بنجاح",
                    "Notification sent successfully");
            }
            catch (FirebaseMessagingException ex)
                when (ex.MessagingErrorCode == MessagingErrorCode.Unregistered ||
                      ex.MessagingErrorCode == MessagingErrorCode.InvalidArgument)
            {
                return Result<bool>.Failure(
                    [Error.Validation(ErrorCodes.InvalidFcmToken,
                        "رمز الجهاز غير صالح",
                        "Invalid FCM token")],
                    "رمز الجهاز غير صالح",
                    "Invalid FCM token",
                    400);
            }
            catch (Exception ex)
            {
                return Result<bool>.Failure(
                    [Error.Failure("فشل إرسال الإشعار", ex.Message,
                        ErrorCodes.MessageSendFailed)],
                    "فشل إرسال الإشعار",
                    "Failed to send notification",
                    500);
            }
        }

    }
}
