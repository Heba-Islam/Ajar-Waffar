using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.RequestSpecification
{
    public class OverlappingPendingRequestSpecification : BaseSpecification<RentalRequest, int>
    {
        public OverlappingPendingRequestSpecification(int itemId, DateOnly startDate, DateOnly endDate, int excludeRequestId)
           : base(r =>
           r.ItemId == itemId &&
           r.Id != excludeRequestId &&
           r.rentalRequestStatus == RequestStatus.Pending &&
           r.StartDate < endDate &&
           r.EndDate > startDate)
        {
            AddInclude(r => r.Item);
        }
    }
}
