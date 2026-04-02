using Ajar_Waffer.Domain.Entities.ChatModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Services.SpecificationServices.ChatSpecification;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.ChatDTOs;
using Ajar_Waffer.Shared.Notifications;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class ChatService :IChatService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;
        private readonly IMapper _mapper;

        public ChatService(
            IUnitOfWork unitOfWork,
            INotificationService notificationService,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _mapper = mapper;
        }

        public async Task<Result<MessageResponseDto>> SendMessageAsync(string senderId, string senderName, SendMessageDto dto)
        {
            try
            {
                var message = _mapper.Map<Message>(dto);
                message.SenderId = senderId;

                await _unitOfWork.GetRepository<Message, int>().AddAsync(message);
                await _unitOfWork.SaveChangesAsync();

               
                var (title, body, data) = message.Type == MessageType.Location
                    ? NotificationTemplates.NewLocation(senderName, message.Id.ToString())
                    : NotificationTemplates.NewMessage(senderName, dto.Content, message.Id.ToString());



                await _notificationService.SendToUserAsync(dto.ReceiverId, title, body, data);

                var response = _mapper.Map<MessageResponseDto>(message);
                response.SenderName = senderName;

                return Result<MessageResponseDto>.Success(
                    response, "تم إرسال الرسالة بنجاح", "Message sent successfully", 201);
            }
            catch
            {
                return Result<MessageResponseDto>.Failure(
                    [Error.Failure("فشل إرسال الرسالة", "Failed to send message",
                    ErrorCodes.MessageSendFailed)],
                    "فشل إرسال الرسالة", "Failed to send message", 500);
            }
        }

        public async Task<Result<LocationResponseDto>> SendLocationAsync(string senderId, string senderName, SendLocationDto dto)
        {
            try
            {
                // 1. Create Message
                var message = new Message
                {
                    Content = $"{dto.Latitude},{dto.Longitude}",
                    Type = MessageType.Location,
                    SenderId = senderId,
                    ReceiverId = dto.ReceiverId
                };

                await _unitOfWork.GetRepository<Message, int>().AddAsync(message);

                // 2. Create Location (بدون SaveChanges لسه)
                var location = new UserLocation
                {
                    Latitude = dto.Latitude,
                    Longitude = dto.Longitude,
                    Address = dto.Address,
                    UserId = senderId,
                    Message = message // 🔥 أهم تعديل
                };

                await _unitOfWork.GetRepository<UserLocation, int>().AddAsync(location);

                // 3. Save مرة واحدة بس
                await _unitOfWork.SaveChangesAsync();

                // 4. Notification باستخدام template
                var (title, body, data) = NotificationTemplates.NewLocation(senderName, message.Id.ToString());

                await _notificationService.SendToUserAsync(dto.ReceiverId, title, body, data);

                // 5. Response
                var response = _mapper.Map<LocationResponseDto>(location);
                response.Username = senderName;

                return Result<LocationResponseDto>.Success(
                    response,
                    "تم إرسال الموقع بنجاح",
                    "Location sent successfully",
                    201);
            }
            catch
            {
                return Result<LocationResponseDto>.Failure(
                    [Error.Failure("فشل إرسال الموقع", "Failed to send location",
                ErrorCodes.LocationSendFailed)],
                    "فشل إرسال الموقع",
                    "Failed to send location",
                    500);
            }
        }

        public async Task<Result<IEnumerable<MessageResponseDto>>> GetConversationAsync(string userId1, string userId2)
        {
            var messages = await _unitOfWork
                .GetRepository<Message, int>()
                .GetAllAsync(new ConversationMessagesSpecification(userId1, userId2));

            var data = _mapper.Map<IEnumerable<MessageResponseDto>>(messages);

            return Result<IEnumerable<MessageResponseDto>>.Success(
                data,
                "تم جلب المحادثة بنجاح",
                "Conversation retrieved successfully");
        }

        public async Task<Result<PaginatedResult<MessageResponseDto>>> GetConversationPagedAsync(string userId1, string userId2, int pageIndex, int pageSize)
        {
            var repo = _unitOfWork.GetRepository<Message, int>();
            var messages = await repo.GetAllAsync(new PagedConversationSpecification(userId1, userId2, pageIndex, pageSize));
            var count = await repo.CountAsync(new ConversationMessagesSpecification(userId1, userId2));
            var data = _mapper.Map<IEnumerable<MessageResponseDto>>(messages);
            var paginated = new PaginatedResult<MessageResponseDto>(pageIndex, pageSize, count, data);

            return Result<PaginatedResult<MessageResponseDto>>.Success(
                paginated,
                "تم جلب الرسائل بنجاح",
                "Messages retrieved successfully");
        }

        public async Task<Result<bool>> MarkAsReadAsync(int messageId)
        {
            var message = await _unitOfWork
                .GetRepository<Message, int>()
                .GetByIdAsync(messageId);

            if (message is null)
                return Result<bool>.Failure(
                    [Error.NotFound(ErrorCodes.MessageNotFound,
                        "الرسالة غير موجودة",
                        "Message not found")],
                    "الرسالة غير موجودة",
                    "Message not found",
                    404);

            message.IsRead = true;
            _unitOfWork.GetRepository<Message, int>().Update(message);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(
                true,
                "تم تحديث حالة الرسالة",
                "Message marked as read");
        }

        public async Task<Result<IEnumerable<ConversationSummaryDto>>> GetConversationsAsync(string currentUserId)
        {
            // 1. جيب كل الرسائل اللي الـ user طرف فيها
            var allMessages = await _unitOfWork
                .GetRepository<Message, int>()
                .GetAllAsync(new UserConversationsSpecification(currentUserId));

            if (!allMessages.Any())
                return Result<IEnumerable<ConversationSummaryDto>>.Success(
                    Enumerable.Empty<ConversationSummaryDto>(),
                    "لا توجد محادثات",
                    "No conversations found");

            // 2. جمّع آخر رسالة لكل محادثة
            var conversations = allMessages
                .GroupBy(m =>
                    m.SenderId == currentUserId ? m.ReceiverId : m.SenderId)
                .Select(g =>
                {
                    var lastMsg = g.OrderByDescending(m => m.SentAt).First();
                    var otherUser = lastMsg.SenderId == currentUserId
                        ? lastMsg.Receiver
                        : lastMsg.Sender;

                    return new { LastMessage = lastMsg, OtherUser = otherUser };
                })
                .OrderByDescending(x => x.LastMessage.SentAt)
                .ToList();

            // 3. جيب الـ unread count لكل محادثة
            var repo = _unitOfWork.GetRepository<Message, int>();
            var result = new List<ConversationSummaryDto>();

            foreach (var conv in conversations)
            {
                var unreadCount = await repo.CountAsync(
                    new UnreadCountByPairSpecification(currentUserId, conv.OtherUser.Id));

                result.Add(new ConversationSummaryDto
                {
                    UserId = conv.OtherUser.Id,
                    Username = conv.OtherUser.UserName ?? string.Empty,
                    ProfileImage = conv.OtherUser.ImageUrl, // لو عندك الـ field ده
                    LastMessageContent = conv.LastMessage.Type == MessageType.Location
                        ? "شارك موقعه معك"
                        : conv.LastMessage.Content,
                    LastMessageType = (int)conv.LastMessage.Type,
                    LastMessageAt = conv.LastMessage.SentAt,
                    UnreadCount = unreadCount
                });
            }

            return Result<IEnumerable<ConversationSummaryDto>>.Success(
                result,
                "تم جلب المحادثات بنجاح",
                "Conversations retrieved successfully");
        }

        public async Task<Result<int>> GetUnreadCountAsync(string currentUserId, string otherUserId)
        {
            var count = await _unitOfWork
                .GetRepository<Message, int>()
                .CountAsync(new UnreadCountByPairSpecification(currentUserId, otherUserId));

            return Result<int>.Success(
                count,
                "تم جلب العدد بنجاح",
                "Unread count retrieved successfully");
        }


    }
}

