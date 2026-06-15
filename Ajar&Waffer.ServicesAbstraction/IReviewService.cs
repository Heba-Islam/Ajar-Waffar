using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.ReviewDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IReviewService
    {
        Task<Result<ReviewResponseDTO>> AddReviewAsync(
        string currentUserId, AddReviewRequestDTO dto);

        Task<Result<IReadOnlyList<ReviewResponseDTO>>> GetItemReviewsAsync(
            int itemId, int pageIndex = 1, int pageSize = 10);

        Task<Result<IReadOnlyList<ReviewResponseDTO>>> GetUserReviewsAsync(
            string userId, int pageIndex = 1, int pageSize = 10);

        Task<Result<IReadOnlyList<ReviewResponseDTO>>> GetReviewsAboutUserAsync(
            string userId, int pageIndex = 1, int pageSize = 10);

        Task<Result<bool>> DeleteReviewAsync(string currentUserId, int reviewId);
    }
}
