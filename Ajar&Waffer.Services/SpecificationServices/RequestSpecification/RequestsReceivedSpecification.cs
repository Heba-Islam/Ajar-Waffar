using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.RequestSpecification
{
    public class RequestsReceivedSpecification : BaseSpecification<RentalRequest, int>
    {
        public RequestsReceivedSpecification(
            string ownerId, int pageIndex, int pageSize, RequestStatus? status)
            : base(r => r.Item.OwnerId == ownerId &&
                        (!status.HasValue || r.rentalRequestStatus == status.Value))
        {
            AddInclude(r => r.Item);
            AddInclude(r => r.Item.Images);
            AddInclude(r => r.Rentee);
            AddInclude(r => r.Rentee.Address!);
            AddOrderByDescending(r => r.CreatedAt);
            ApplyPaging(pageIndex, pageSize);
        }
    }
    public class RequestsReceivedCountSpecification : BaseSpecification<RentalRequest, int>
    {
        public RequestsReceivedCountSpecification(string ownerId, RequestStatus? status)
            : base(r => r.Item.OwnerId == ownerId &&
                        (!status.HasValue || r.rentalRequestStatus == status.Value))
        { }
    }
}
