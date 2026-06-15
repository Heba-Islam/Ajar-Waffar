using Ajar_Waffer.Domain.Entities.NotificationModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Services.SpecificationServices.NotificationSpecification;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.ChatDTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DeviceService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // كل جهاز جديد بيتضاف — مش بيحل محل القديم
        public async Task<Result<bool>> RegisterOrUpdateDeviceAsync(string userId, RegisterDeviceDto dto)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<UserDevice, int>();

                // لو نفس الـ token موجود → حدّث فقط LastSeenAt
                var existing = await repo.GetByIdAsync(
                    new DeviceByTokenSpecification(dto.FcmToken));

                if (existing is not null)
                {
                    existing.LastSeenAt = DateTime.UtcNow;
                    existing.DevicePlatform = dto.DevicePlatform;
                    existing.IsActive = true;
                    repo.Update(existing);
                }
                else
                {
                    // جهاز جديد → أضفه
                    var device = new UserDevice
                    {
                        UserId = userId,
                        FcmToken = dto.FcmToken,
                        DevicePlatform = dto.DevicePlatform
                    };
                    await repo.AddAsync(device);
                }

                await _unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(true, "تم تسجيل الجهاز", "Device registered");
            }
            catch
            {
                return Result<bool>.Failure(
                    [Error.Failure("فشل التسجيل", "Registration failed",
                    ErrorCodes.DeviceRegFailed)],
                    "فشل تسجيل الجهاز", "Device registration failed", 500);
            }
        }

        // بيجيب كل الـ tokens النشطة لليوزر
        public async Task<Result<IEnumerable<string>>> GetAllTokensAsync(string userId)
        {
            var devices = await _unitOfWork
                .GetRepository<UserDevice, int>()
                .GetAllAsync(new AllUserDevicesSpecification(userId));

            var tokens = devices.Select(d => d.FcmToken).ToList();

            return tokens.Any()
                ? Result<IEnumerable<string>>.Success(
                    tokens, "تم جلب الأجهزة", "Tokens retrieved")
                : Result<IEnumerable<string>>.Failure(
                    [Error.NotFound(ErrorCodes.DeviceNotFound,
                    "لا توجد أجهزة مسجلة", "No devices found")],
                    "لا توجد أجهزة", "No devices found", 404);
        }

        // عند Logout → عطّل الجهاز الحالي بس، مش كلهم
        public async Task<Result<bool>> RemoveDeviceAsync(string userId, string fcmToken)
        {
            var repo = _unitOfWork.GetRepository<UserDevice, int>();
            var device = await repo.GetByIdAsync(new DeviceByTokenSpecification(fcmToken));

            if (device is null || device.UserId != userId)
                return Result<bool>.Success(true, "لا يوجد جهاز", "No device");

            device.IsActive = false;
            repo.Update(device);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true, "تم تعطيل الجهاز", "Device deactivated");
        }
    }
}
