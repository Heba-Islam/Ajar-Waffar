using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface INotificationService
    {
        
        Task SendToUsersAsync(IEnumerable<string> userIds, NotificationPayload payload);
        Task SendToUserAsync(string userId, NotificationPayload payload);
    }
}
