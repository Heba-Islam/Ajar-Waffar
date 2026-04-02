using Ajar_Waffer.Domain.Entities.ReviewModule;
using Ajar_Waffer.Shared.DTOs.ReviewDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ReviewSpecifications
{
    public class ReviewUserSpecification : BaseSpecification<Review, int>
    {
        // Duplicate check على (author, reviewedUser, type)
        public ReviewUserSpecification(string authorId, string reviewedUserId, ReviewType type)
            : base(r => r.AuthorId == authorId
                     && r.ReviewedUserId == reviewedUserId
                     && r.ReviewType == (int)type)
        { }
    }
}
