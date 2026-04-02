using Ajar_Waffer.Domain.Entities.ReviewModule;
using Ajar_Waffer.Shared.DTOs.ReviewDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ReviewSpecifications
{
    public class ReviewSpecification : BaseSpecification<Review, int>
    {
        // Get all reviews for an item
        public ReviewSpecification(int itemId, int pageIndex, int pageSize)
            : base(r => r.ItemId == itemId && r.ReviewType ==(int) ReviewType.RenterToItem)
        {
            AddInclude(r => r.Author);
            AddOrderByDescending(r => r.CreateAt);
        }

        // Get reviews written by a user
        public ReviewSpecification(string authorId, int pageIndex, int pageSize)
            : base(r => r.AuthorId == authorId)
        {
            AddInclude(r => r.Author);
            AddInclude(r => r.Item);
            AddOrderByDescending(r => r.CreateAt);
        }

        // Get reviews about a user (as owner or renter)
        public static ReviewSpecification ForReviewedUser(string reviewedUserId, int pageIndex, int pageSize)
        {
            return new ReviewSpecification(reviewedUserId, pageIndex, pageSize, isReviewedUser: true);
        }

        // Check duplicate
        public ReviewSpecification(string authorId, int itemId, ReviewType type)
            : base(r => r.AuthorId == authorId && r.ItemId == itemId && r.ReviewType == (int) type)
        { }

        // Private ctor for reviewed user
        private ReviewSpecification(string userId, int pageIndex, int pageSize, bool isReviewedUser)
            : base(r => r.ReviewedUserId == userId)
        {
            AddInclude(r => r.Author);
            AddInclude(r => r.Item);
            AddOrderByDescending(r => r.CreateAt);
        }

        // Single review by id with includes
        public ReviewSpecification(int reviewId)
            : base(r => r.Id == reviewId)
        {
            AddInclude(r => r.Author);
            AddInclude(r => r.Item);
        }
    }
}
