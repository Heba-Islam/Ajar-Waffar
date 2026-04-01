using Ajar_Waffer.Shared.CommonResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface INotificationService
    {
        Task<Result<bool>> SendToUserAsync(
            string userId,
            string title,
            string body,
            Dictionary<string, string>? data = null);

        Task<Result<bool>> SendToMultipleAsync(
            IEnumerable<string> userIds,
            string title,
            string body,
            Dictionary<string, string>? data = null);

        Task<Result<bool>> SendToTokenAsync(
            string fcmToken,
            string title,
            string body,
            Dictionary<string, string>? data = null);
    }
}
