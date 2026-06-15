using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.RequestSpecification
{
    public class RequestsSentSpecification : BaseSpecification<RentalRequest, int>
    {
        public RequestsSentSpecification(
            string renteeId, int pageIndex, int pageSize, RequestStatus? status)
            : base(r => r.RenteeId == renteeId &&
                        (!status.HasValue || r.rentalRequestStatus == status.Value))
        {
            AddInclude(r => r.Item);
            AddInclude(r => r.Item.Images);
            AddInclude(r => r.Item.Owner);
            AddInclude(r => r.Item.Owner.Address!);
            AddOrderByDescending(r => r.CreatedAt);
            ApplyPaging(pageIndex, pageSize);
        }
    }

    public class RequestsSentCountSpecification : BaseSpecification<RentalRequest, int>
    {
        public RequestsSentCountSpecification(string renteeId, RequestStatus? status)
            : base(r => r.RenteeId == renteeId &&
                        (!status.HasValue || r.rentalRequestStatus == status.Value))
        { }
    }
}
