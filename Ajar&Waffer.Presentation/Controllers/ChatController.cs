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
    public class ChatController:ApiBaseController
    {
        private readonly IChatService _chatService;

        public ChatController(IChatService chatService)
            => _chatService = chatService;

        // POST api/chat/Sendmessages
        [HttpPost("sendMessage")]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageDto dto)
        {
            var senderId = GetUserId();
            var senderName = User.Identity!.Name!;
            var result = await _chatService.SendMessageAsync(senderId, senderName, dto);
            return HandleResult(result);
        }

        // POST api/chat/SendLocation
        [HttpPost("sendLocation")]
        public async Task<IActionResult> SendLocation([FromBody] SendLocationDto dto)
        {
            var senderId = GetUserId();
            var senderName = User.Identity!.Name!;
            var result = await _chatService.SendLocationAsync(senderId, senderName, dto);
            return HandleResult(result);
        }

        // GET api/chat/conversations
        [HttpGet("conversations")]
        public async Task<IActionResult> GetConversations()
        {
            var userId = GetUserId();
            var result = await _chatService.GetConversationsAsync(userId);
            return HandleResult(result);
        }

        // GET api/chat/conversations/{otherUserId}/messages?pageIndex=1&pageSize=20
        [HttpGet("conversations/{otherUserId}/messages")]
        public async Task<IActionResult> GetMessages(
            string otherUserId,
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 20)
        {
            var userId = GetUserId();
            var result = await _chatService.GetConversationPagedAsync(
                userId, otherUserId, pageIndex, pageSize);
            return HandleResult(result);
        }

        // GET api/chat/conversations/{otherUserId}/unread-count
        [HttpGet("conversations/{otherUserId}/unread-count")]
        public async Task<IActionResult> GetUnreadCount(string otherUserId)
        {
            var userId = GetUserId();
            var result = await _chatService.GetUnreadCountAsync(userId, otherUserId);
            return HandleResult(result);
        }

        // PUT api/chat/messages/{messageId}/read
        [HttpPut("messages/{messageId}/read")]
        public async Task<IActionResult> MarkAsRead(int messageId)
        {
            var result = await _chatService.MarkAsReadAsync(messageId);
            return HandleResult(result);
        }

        private string GetUserId()
            => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }
}

