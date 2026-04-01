using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.DTOs.ChatDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Presentation.Controllers
{
    [Authorize]
    public class DeviceController :ApiBaseController
    {
        private readonly IDeviceService _deviceService;

        public DeviceController(IDeviceService deviceService)
            => _deviceService = deviceService;

        // POST api/devices/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDeviceDto dto)
        {
            var result = await _deviceService
                .RegisterOrUpdateDeviceAsync(GetUserId(), dto);

            return HandleResult(result);
        }

        // DELETE api/devices/unregister
        [HttpDelete("unregister")]
        public async Task<IActionResult> Unregister()
        {
            var result = await _deviceService.RemoveDeviceAsync(GetUserId());
            return HandleResult(result);
        }

        private string GetUserId()
            => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }
}
