using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.CommonResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class NotificationService:INotificationService
    {
        private readonly IFcmService _fcmService;
        private readonly IDeviceService _deviceService;

        public NotificationService(IFcmService fcmService, IDeviceService deviceService)
        {
            _fcmService = fcmService;
            _deviceService = deviceService;
        }

        // إرسال لـ userId مباشرة — هو اللي يجيب الـ token
        public async Task<Result<bool>> SendToUserAsync(
            string userId, string title, string body,
            Dictionary<string, string>? data = null)
        {
            var tokenResult = await _deviceService.GetLatestTokenAsync(userId);

            if (!tokenResult.IsSuccess)
                return Result<bool>.Failure(
                    [Error.NotFound(ErrorCodes.DeviceNotFound,
                        "المستخدم مش عنده جهاز مسجل",
                        "User has no registered device")],
                    "المستخدم مش عنده جهاز مسجل",
                    "User has no registered device",
                    404);

            var fcmResult = await _fcmService.SendAsync(
                tokenResult.Data!, title, body, data);

            if (!fcmResult.IsSuccess &&
                fcmResult.Errors?.Any(e => e.Code == ErrorCodes.InvalidFcmToken) == true)
            {
                await _deviceService.RemoveDeviceAsync(userId);
            }

            return fcmResult;
        }

        // إرسال لأكتر من يوزر دفعة واحدة
        public async Task<Result<bool>> SendToMultipleAsync(
            IEnumerable<string> userIds, string title, string body,
            Dictionary<string, string>? data = null)
        {
            var tasks = userIds.Select(id => SendToUserAsync(id, title, body, data));
            var results = await Task.WhenAll(tasks);

            // لو واحدة على الأقل نجحت، بنعتبرها success
            return results.Any(r => r.IsSuccess)
                ? Result<bool>.Success(true, "تم الإرسال", "Sent successfully")
                : Result<bool>.Failure(
                    [Error.Failure("فشل الإرسال للكل", "Failed to send to all users",
                        ErrorCodes.MessageSendFailed)],
                    "فشل إرسال الإشعارات",
                    "Failed to send notifications",
                    500);
        }

        // إرسال لـ token مباشرة لو عندك الـ token جاهز
        public async Task<Result<bool>> SendToTokenAsync(
            string fcmToken, string title, string body,
            Dictionary<string, string>? data = null)
            => await _fcmService.SendAsync(fcmToken, title, body, data);
    }
}

