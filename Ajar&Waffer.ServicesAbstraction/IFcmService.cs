using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.Notifications;
using FirebaseAdmin.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IFcmService
    {
        event Action<List<string>>? InvalidTokensDetected;
        Task<List<string>> SendToMultipleAsync(IEnumerable<string> tokens, NotificationPayload payload);
        Task<Result<bool>> SendToTokenAsync(string token, NotificationPayload payload);
        void CleanInvalidTokens(string[] tokens, BatchResponse response);
        
    }
}
