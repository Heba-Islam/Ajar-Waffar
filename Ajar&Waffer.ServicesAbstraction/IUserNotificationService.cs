using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.NotificationDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IUserNotificationService
    {
        Task<Result<PaginatedResult<NotificationResponseDto>>> GetMyNotificationsAsync(string userId, int pageIndex, int pageSize);
        Task<Result<int>> GetUnreadCountAsync(string userId);
        Task<Result<bool>> MarkAsReadAsync(int notificationId, string userId);
        Task<Result<bool>> MarkAllAsReadAsync(string userId);
    }
}
