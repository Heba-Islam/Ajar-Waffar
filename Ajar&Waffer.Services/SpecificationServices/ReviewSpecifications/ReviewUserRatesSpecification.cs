using Ajar_Waffer.Domain.Entities.ReviewModule;
using Ajar_Waffer.Shared.DTOs.ReviewDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ReviewSpecifications
{
    public class ReviewUserRatesSpecification : BaseSpecification<Review, int>
    {
        public ReviewUserRatesSpecification(string reviewedUserId)
            : base(r => r.ReviewedUserId == reviewedUserId
                     && (r.ReviewType == (int)ReviewType.RenterToOwner
                      || r.ReviewType == (int)ReviewType.OwnerToRenter))
        { }

    }
}
