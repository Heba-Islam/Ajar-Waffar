using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.ChatDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IDeviceService
    {
        Task<Result<bool>> RegisterOrUpdateDeviceAsync(string userId, RegisterDeviceDto dto);
        Task<Result<string>> GetLatestTokenAsync(string userId);
        Task<Result<bool>> RemoveDeviceAsync(string userId);
    }
}
