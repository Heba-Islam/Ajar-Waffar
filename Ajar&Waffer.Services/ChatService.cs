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
        private readonly IFileStorageService _fileStorageService;

        public ChatService(IUnitOfWork unitOfWork,INotificationService notificationService,
            IMapper mapper, IFileStorageService fileStorageService)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _mapper = mapper;
            _fileStorageService = fileStorageService;
        }

        public async Task<Result<MessageResponseDto>> SendMessageAsync(string senderId, string senderName, SendMessageDto dto)
        {
            if(dto.Type>2 || dto.Type < 0)
            {
                return Result<MessageResponseDto>.Failure(
                    [Error.Validation(ErrorCodes.ValidationError,
                    "نوع الرسالة غير صالح", "Invalid message type")],
                    "نوع الرسالة غير صالح", "Invalid message type", 400);
            }
            // Validate حسب الـ type
            var validationError = ValidateByType(dto);
            if (validationError is not null) return validationError;

            try
            {
                var message = new Message
                {
                    Type = (MessageType)dto.Type,
                    SenderId = senderId,
                    ReceiverId = dto.ReceiverId,
                    Content = dto.Type==0?dto.Content:null,
                    Latitude = dto.Type==1?dto.Latitude:null,
                    Longitude = dto.Type==1?dto.Longitude:null,
                    Address = dto.Type==1?dto.Address:null
                };
                if(dto.Type==2)
                {
                    var uploadResult = await _fileStorageService.UploadImageAsync(dto.ImageUrl!,"Chat/Images");
                    if (!uploadResult.IsSuccess)
                    {
                        return Result<MessageResponseDto>.Failure(
                            [Error.Failure("فشل رفع الصورة", "Image upload failed",
                            ErrorCodes.MessageSendFailed)],
                            "فشل رفع الصورة", "Image upload failed", 500);
                    }
                    message.ImageUrl = uploadResult.Data!.Url;
                }

                await _unitOfWork.GetRepository<Message, int>().AddAsync(message);
                await _unitOfWork.SaveChangesAsync();

                // بعت notification لكل أجهزة المستلم
                var payload = BuildPayload(dto.Type, senderName,
                    dto.Content, message.Id.ToString());

                await _notificationService.SendToUserAsync(dto.ReceiverId, payload);

                var response = _mapper.Map<MessageResponseDto>(message);
                response.SenderName = senderName;

                return Result<MessageResponseDto>.Success(
                    response, "تم إرسال الرسالة", "Message sent", 201);
            }
            catch
            {
                return Result<MessageResponseDto>.Failure(
                    [Error.Failure("فشل الإرسال", "Send failed",
                ErrorCodes.MessageSendFailed)],
                    "فشل إرسال الرسالة", "Failed to send", 500);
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
                    LastMessageType = (int)conv.LastMessage.Type,
                    LastMessageAt = conv.LastMessage.SentAt,
                    UnreadCount = unreadCount
                });
                if(conv.LastMessage.Type == MessageType.Text)
                    result.Last().LastMessageContent = conv.LastMessage.Content ?? string.Empty;
                else if(conv.LastMessage.Type == MessageType.Location)
                    result.Last().LastMessageContent = conv.LastMessage.Address ?? "موقع جغرافي";
                else if(conv.LastMessage.Type == MessageType.Image)
                    result.Last().LastMessageContent = "صورة";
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

        private Result<MessageResponseDto>? ValidateByType(SendMessageDto dto)
        {
            return dto.Type switch
            {
                0 when string.IsNullOrWhiteSpace(dto.Content) =>
                    Result<MessageResponseDto>.Failure(
                        [Error.Validation(ErrorCodes.ValidationError,
                    "الرسالة النصية لا يمكن أن تكون فارغة",
                    "Text content is required")],
                        "محتوى الرسالة مطلوب", "Content required", 400),

                1 when dto.Latitude is null || dto.Longitude is null =>
                    Result<MessageResponseDto>.Failure(
                        [Error.Validation(ErrorCodes.ValidationError,
                    "الموقع غير مكتمل",
                    "Latitude and Longitude are required")],
                        "الموقع غير مكتمل", "Location incomplete", 400),

                2 when dto.ImageUrl is null =>
                    Result<MessageResponseDto>.Failure(
                        [Error.Validation(ErrorCodes.ValidationError,
                    "رابط الصورة مطلوب",
                    "Image URL is required")],
                        "رابط الصورة مطلوب", "Image URL required", 400),

                _ => null
            };
        }

        private static NotificationPayload BuildPayload(int type, string senderName,string? content, string messageId) 
            => type switch
            {
                1 => NotificationTemplates.NewLocationMessage(senderName, messageId),
                2 => NotificationTemplates.NewImageMessage(senderName, messageId),
                _ => NotificationTemplates.NewTextMessage(
                                    senderName, content ?? "", messageId)
            };


    }
}

