using Ajar_Waffer.Services;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.DTOs.ChatDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace Ajar_Waffer.API.Hubs
{
    [Authorize]
    public class ChatHub:Hub
    {
        private readonly IChatService _chatService;
        private readonly IDeviceService _deviceService;

        public ChatHub(IChatService chatService, IDeviceService deviceService)
        {
            _chatService = chatService;
            _deviceService = deviceService;
        }

        // ── Connection ────────────────────────────────────────────

        public override async Task OnConnectedAsync()
        {
            var userId = GetUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, userId);
                await Clients.OthersInGroup(userId)
                             .SendAsync("UserOnline", userId);
            }

            

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = GetUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
                await Clients.OthersInGroup(userId)
                             .SendAsync("UserOffline", userId);
            }

            await base.OnDisconnectedAsync(exception);
        }

        // ── FCM ───────────────────────────────────────────────────

        public async Task RegisterDevice(RegisterDeviceDto dto)
        {
            var result = await _deviceService
                .RegisterOrUpdateDeviceAsync(GetUserId()!, dto);

            if (!result.IsSuccess)
                await Clients.Caller.SendAsync("Error", result.MessageEn);
        }

        // ── Messages ──────────────────────────────────────────────

        public async Task SendMessage(SendMessageDto dto)
        {
            var result = await _chatService
                .SendMessageAsync(GetUserId()!, GetUsername(), dto);

            if (!result.IsSuccess)
            {
                await Clients.Caller.SendAsync("Error", result.MessageEn);
                return;
            }

            // بيوصل لكل أجهزة المستلم دفعة واحدة
            await Clients.Group(dto.ReceiverId)
                         .SendAsync("ReceiveMessage", result.Data);

            await Clients.Caller
                         .SendAsync("MessageSent", result.Data);
        }

        public async Task SendLocation(SendLocationDto dto)
        {
            var result = await _chatService
                .SendLocationAsync(GetUserId()!, GetUsername(), dto);

            if (!result.IsSuccess)
            {
                await Clients.Caller.SendAsync("Error", result.MessageEn);
                return;
            }

            await Clients.Group(dto.ReceiverId)
                         .SendAsync("ReceiveLocation", result.Data);

            await Clients.Caller
                         .SendAsync("LocationSent", result.Data);
        }

        // ── Typing ──────────────────────────────────────────
        public async Task Typing(string receiverId)
        {
            await Clients.Group(receiverId)
                .SendAsync("UserTyping", GetUserId());
        }

        // ── Read Receipt ──────────────────────────────────────────

        public async Task MarkAsRead(int messageId, string senderId)
        {
            var result = await _chatService.MarkAsReadAsync(messageId);

            if (!result.IsSuccess)
            {
                await Clients.Caller.SendAsync("Error", result.MessageEn);
                return;
            }

            // بلّغ المرسل الأصلي إن رسالته اتقرأت
            await Clients.Group(senderId)
                         .SendAsync("MessageRead", messageId);

        }

        // ── Logout ────────────────────────────────────────────────

        public async Task Logout()
        {
            var userId = GetUserId()!;
            var result = await _deviceService.RemoveDeviceAsync(userId);

            if (!result.IsSuccess)
                await Clients.Caller.SendAsync("Error", result.MessageEn);
        }

        // ── Helpers ───────────────────────────────────────────────

        private string? GetUserId()
            => Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        private string GetUsername()
            => Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";
    }
}
