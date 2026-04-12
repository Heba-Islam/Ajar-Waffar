using Ajar_Waffer.Domain.Entities.NotificationModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Services.SpecificationServices.NotificationSpecification;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IFcmService _fcmService;
        private readonly IDeviceService _deviceService;
        private readonly IUnitOfWork _unitOfWork;

        public NotificationService(IFcmService fcmService,IDeviceService deviceService,IUnitOfWork unitOfWork)
        {
            _fcmService = fcmService;
            _deviceService = deviceService;
            _unitOfWork = unitOfWork;

            _fcmService.InvalidTokensDetected += OnInvalidTokensDetected;
        }

        // بيبعت لكل أجهزة اليوزر
        public async Task SendToUserAsync(string userId, NotificationPayload payload)
        {
            var tokensResult = await _deviceService.GetAllTokensAsync(userId);
            if (!tokensResult.IsSuccess) return;

            await _fcmService.SendToMultipleTokensAsync(tokensResult.Data!, payload);
        }

        // بيبعت لأكتر من يوزر دفعة واحدة — مفيد للـ Orders مثلاً
        public async Task SendToUsersAsync(IEnumerable<string> userIds, NotificationPayload payload)
        {
            var allTokens = new List<string>();

            foreach (var userId in userIds)
            {
                var result = await _deviceService.GetAllTokensAsync(userId);
                if (result.IsSuccess)
                    allTokens.AddRange(result.Data!);
            }

            if (allTokens.Any())
                await _fcmService.SendToMultipleTokensAsync(allTokens, payload);
        }

        // تنظيف الـ tokens المنتهية من الـ DB
        private void OnInvalidTokensDetected(List<string> invalidTokens)
        {
            _ = Task.Run(async () =>
            {
                foreach (var token in invalidTokens)
                {
                    var device = await _unitOfWork
                        .GetRepository<UserDevice, int>()
                        .GetByIdAsync(new DeviceByTokenSpecification(token));

                    if (device is null) continue;

                    device.IsActive = false;
                    _unitOfWork.GetRepository<UserDevice, int>().Update(device);
                }
                await _unitOfWork.SaveChangesAsync();
            });
        }
        public void Dispose()
        {
            _fcmService.InvalidTokensDetected -= OnInvalidTokensDetected;
        }
    }
}

