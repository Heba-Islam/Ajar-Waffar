using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.DTOs.ReviewDTOs;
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
    public class ReviewController : ApiBaseController
    {
        private readonly IReviewService _reviewService;
        int pageIndex = 1, pageSize = 10;

        public ReviewController(IReviewService reviewService)
            => _reviewService = reviewService;

        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // POST api/AddReview
        [HttpPost("AddReview")]
        public async Task<IActionResult> AddReview([FromBody] AddReviewRequestDTO dto)
        {
            var result = await _reviewService.AddReviewAsync(CurrentUserId, dto);
            return HandleResult(result);
        }

        // GET api/reviews/items/{itemId}
        [HttpGet("items/{itemId:int}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetItemReviews(int itemId)
        {
            var result = await _reviewService.GetItemReviewsAsync(itemId, pageIndex  , pageSize);
            return HandleResult(result);
        }

        // GET api/reviews/users/{userId}/written
        [HttpGet("users/{userId}/written")]
        public async Task<IActionResult> GetReviewsByUser(string userId)
        {
            var result = await _reviewService.GetUserReviewsAsync(userId, pageIndex, pageSize);
            return HandleResult(result);
        }

        // GET api/reviews/users/{userId}/received
        [HttpGet("users/{userId}/received")]
        public async Task<IActionResult> GetReviewsAboutUser(string userId)
        {
            var result = await _reviewService.GetReviewsAboutUserAsync(userId, pageIndex, pageSize);
            return HandleResult(result);
        }

        // DELETE api/reviews/{reviewId}
        [HttpDelete("{reviewId:int}")]
        public async Task<IActionResult> DeleteReview(int reviewId)
        {
            var result = await _reviewService.DeleteReviewAsync(CurrentUserId, reviewId);
            return HandleResult(result);
        }
    }
}
