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

        public async Task<Result<bool>> RegisterOrUpdateDeviceAsync(string userId, RegisterDeviceDto dto)
        {
            try
            {
                var repo = _unitOfWork.GetRepository<UserDevice, int>();
                var existing = await repo.GetByIdAsync(new UserDeviceByUserSpecification(userId));

                if (existing is not null)
                {
                    _mapper.Map(dto, existing);
                    existing.LastSeenAt = DateTime.UtcNow;
                    repo.Update(existing);
                }
                else
                {
                    var device = _mapper.Map<UserDevice>(dto);
                    device.UserId = userId;
                    await repo.AddAsync(device);
                }

                await _unitOfWork.SaveChangesAsync();

                return Result<bool>.Success(
                    true,
                    "تم تسجيل الجهاز بنجاح",
                    "Device registered successfully");
            }
            catch
            {
                return Result<bool>.Failure(
                    [Error.Failure("فشل تسجيل الجهاز", "Device registration failed",
                        ErrorCodes.DeviceRegFailed)],
                    "فشل تسجيل الجهاز",
                    "Device registration failed",
                    500);
            }
        }

        public async Task<Result<string>> GetLatestTokenAsync(string userId)
        {
            var device = await _unitOfWork
                .GetRepository<UserDevice, int>()
                .GetByIdAsync(new UserDeviceByUserSpecification(userId));

            if (device is null)
                return Result<string>.Failure(
                    [Error.NotFound(ErrorCodes.DeviceNotFound,
                        "لم يتم العثور على الجهاز",
                        "Device not found")],
                    "لم يتم العثور على الجهاز",
                    "Device not found",
                    404);

            return Result<string>.Success(
                device.FcmToken,
                "تم جلب رمز الجهاز",
                "Token retrieved successfully");
        }

        public async Task<Result<bool>> RemoveDeviceAsync(string userId)
        {
            var repo = _unitOfWork.GetRepository<UserDevice, int>();
            var device = await repo.GetByIdAsync(new UserDeviceByUserSpecification(userId));

            if (device is null)
                return Result<bool>.Failure(
                    [Error.NotFound(ErrorCodes.DeviceNotFound,
                        "لم يتم العثور على الجهاز",
                        "Device not found")],
                    "لم يتم العثور على الجهاز",
                    "Device not found",
                    404);

            repo.Delete(device);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(
                true,
                "تم حذف الجهاز بنجاح",
                "Device removed successfully");
        }
    }
}
