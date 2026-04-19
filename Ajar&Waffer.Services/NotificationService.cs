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
            // 1. احفظ في DB دايماً — حتى لو مفيش جهاز مسجل
            await SaveNotificationAsync(userId, payload);

            // 2. جيب الـ tokens وابعت FCM
            var tokens = await GetActiveTokensAsync(userId);
            if (!tokens.Any()) return;

            var invalidTokens = await _fcmService.SendToMultipleAsync(tokens, payload);
            await DeactivateInvalidTokensAsync(invalidTokens);
        }

        public async Task SendToUsersAsync(IEnumerable<string> userIds, NotificationPayload payload)
        {
            var allTokens = new List<string>();

            foreach (var userId in userIds)
            {
                await SaveNotificationAsync(userId, payload);
                allTokens.AddRange(await GetActiveTokensAsync(userId));
            }

            if (!allTokens.Any()) return;

            var invalidTokens = await _fcmService.SendToMultipleAsync(allTokens, payload);
            await DeactivateInvalidTokensAsync(invalidTokens);
        }

        // ── Helpers ───────────────────────────────────────────────

        private async Task SaveNotificationAsync(string userId, NotificationPayload payload)
        {
            var notification = new UserNotification
            {
                UserId = userId,
                Title = payload.Title,
                Body = payload.Body,
                Type = payload.Type,
                SubType = payload.SubType,
                EntityId = payload.EntityId,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            await _unitOfWork
                .GetRepository<UserNotification, int>()
                .AddAsync(notification);

            await _unitOfWork.SaveChangesAsync();
        }

        private async Task<List<string>> GetActiveTokensAsync(string userId)
        {
            var devices = await _unitOfWork
                .GetRepository<UserDevice, int>()
                .GetAllAsync(new AllUserDevicesSpecification(userId));

            return devices.Select(d => d.FcmToken).ToList();
        }

        private async Task DeactivateInvalidTokensAsync(List<string> invalidTokens)
        {
            if (!invalidTokens.Any()) return;

            var repo = _unitOfWork.GetRepository<UserDevice, int>();

            foreach (var token in invalidTokens)
            {
                var device = await repo.GetByIdAsync(new DeviceByTokenSpecification(token));
                if (device is null) continue;
                device.IsActive = false;
                repo.Update(device);
            }

            await _unitOfWork.SaveChangesAsync();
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

