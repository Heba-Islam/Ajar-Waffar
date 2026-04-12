using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.RequestSpecification
{
    public class OverlappingApprovedRequestSpecification:BaseSpecification<RentalRequest,int>
    {
        public OverlappingApprovedRequestSpecification(int itemId, DateOnly startDate, DateOnly endDate, int excludeRequestId)
        : base(r =>
            r.ItemId == itemId &&
            r.Id != excludeRequestId &&
            r.rentalRequestStatus == RequestStatus.Approved &&
            r.StartDate < endDate &&
            r.EndDate > startDate)
        { }
    }
}
