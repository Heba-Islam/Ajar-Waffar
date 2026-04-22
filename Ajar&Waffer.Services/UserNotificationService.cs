using Ajar_Waffer.Domain.Entities.NotificationModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Services.SpecificationServices.NotificationSpecification;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.NotificationDTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class UserNotificationService : IUserNotificationService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public UserNotificationService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<PaginatedResult<NotificationResponseDto>>> GetMyNotificationsAsync(string userId, int pageIndex, int pageSize)
        {
            var repo = _unitOfWork.GetRepository<UserNotification, int>();
            var spec = new UserNotificationsSpecification(userId, pageIndex, pageSize);
            var count = await repo.CountAsync(new UserNotificationsCountSpecification(userId));
            var items = await repo.GetAllAsync(spec);
            var data = _mapper.Map<IEnumerable<NotificationResponseDto>>(items);

            return Result<PaginatedResult<NotificationResponseDto>>.Success(
                new PaginatedResult<NotificationResponseDto>(pageIndex, pageSize, count, data),
                "تم جلب الإشعارات بنجاح",
                "Notifications fetched successfully");
        }

        public async Task<Result<int>> GetUnreadCountAsync(string userId)
        {
            var count = await _unitOfWork
                .GetRepository<UserNotification, int>()
                .CountAsync(new UnreadNotificationsCountSpecification(userId));

            return Result<int>.Success(count, "تم جلب العدد", "Count fetched");
        }

        public async Task<Result<bool>> MarkAsReadAsync(int notificationId, string userId)
        {
            var notification = await _unitOfWork
                .GetRepository<UserNotification, int>()
                .GetByIdAsync(notificationId);

            if (notification is null)
                return Result<bool>.Failure(
                    [Error.NotFound("NOTIF_NOT_FOUND", "الإشعار غير موجود", "Notification not found")],
                    "الإشعار غير موجود", "Not found", 404);

            if (notification.UserId != userId)
                return Result<bool>.Failure(
                    [Error.Unauthorized("NOTIF_UNAUTHORIZED", "غير مصرح", "Unauthorized")],
                    "غير مصرح", "Unauthorized", 401);

            notification.IsRead = true;
            _unitOfWork.GetRepository<UserNotification, int>().Update(notification);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true, "تم التحديث", "Marked as read");
        }

        public async Task<Result<bool>> MarkAllAsReadAsync(string userId)
        {
            var spec = new UnreadNotificationsCountSpecification(userId);
            var repo = _unitOfWork.GetRepository<UserNotification, int>();
            var unreadSpec = new AllUnreadNotificationsSpecification(userId);
            var unread = await repo.GetAllAsync(unreadSpec);

            foreach (var n in unread)
            {
                n.IsRead = true;
                repo.Update(n);
            }

            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true, "تم تحديث جميع الإشعارات", "All marked as read");
        }
    }
}
