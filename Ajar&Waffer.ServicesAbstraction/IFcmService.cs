using Ajar_Waffer.Shared.CommonResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IFcmService
    {
        Task<Result<bool>> SendAsync(string fcmToken, string title, string body,Dictionary<string, string>? data = null);
    }
}
