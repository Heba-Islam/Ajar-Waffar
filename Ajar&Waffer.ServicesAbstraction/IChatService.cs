using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.ChatDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IChatService
    {
        Task<Result<MessageResponseDto>> SendMessageAsync(string senderId, string senderName, SendMessageDto dto);
        //Task<Result<LocationResponseDto>> SendLocationAsync(string senderId, string senderName, SendLocationDto dto);
        Task<Result<IEnumerable<MessageResponseDto>>> GetConversationAsync(string userId1, string userId2);
        Task<Result<PaginatedResult<MessageResponseDto>>> GetConversationPagedAsync(string userId1, string userId2, int pageIndex, int pageSize);
        Task<Result<bool>> MarkAsReadAsync(int messageId);
        Task<Result<IEnumerable<ConversationSummaryDto>>> GetConversationsAsync(string currentUserId);
        Task<Result<int>> GetUnreadCountAsync(string currentUserId, string otherUserId);

    }
}
