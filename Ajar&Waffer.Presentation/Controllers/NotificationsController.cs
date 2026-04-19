using Ajar_Waffer.ServicesAbstraction;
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
    public class NotificationsController : ApiBaseController
    {
        private readonly IUserNotificationService _service;

        public NotificationsController(IUserNotificationService service)
            => _service = service;
        private string GetUserId()
            => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET api/notifications?pageIndex=1&pageSize=20
        [HttpGet]
        public async Task<IActionResult> GetMyNotifications([FromQuery] int pageIndex = 1,[FromQuery] int pageSize = 20)
        {
            var result = await _service
                .GetMyNotificationsAsync(GetUserId(), pageIndex, pageSize);

            return HandleResult(result);
        }

        // GET api/notifications/unread-count
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadCount()
        {
            var result = await _service.GetUnreadCountAsync(GetUserId());
            return HandleResult(result);
        }

        // PUT api/notifications/{id}/read
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var result = await _service.MarkAsReadAsync(id, GetUserId());
            return HandleResult(result);
        }

        // PUT api/notifications/read-all
        [HttpPut("read-all")]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var result = await _service.MarkAllAsReadAsync(GetUserId());
            return HandleResult(result);
        }

    }
}
