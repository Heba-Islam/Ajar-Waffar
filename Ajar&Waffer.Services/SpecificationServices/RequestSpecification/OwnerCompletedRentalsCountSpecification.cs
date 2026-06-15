using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.RequestSpecification
{
    public class OwnerCompletedRentalsCountSpecification : BaseSpecification<RentalRequest, int>
    {
        public OwnerCompletedRentalsCountSpecification(string OwnerId)
            : base(r => r.Item.OwnerId == OwnerId && r.rentalRequestStatus == RequestStatus.Completed)
        { }
    }
   
}
