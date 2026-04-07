using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.RequestSpecification
{
    public class RenteeCompletedRentalsCountSpecification : BaseSpecification<RentalRequest, int>
    {
        public RenteeCompletedRentalsCountSpecification(string renteeId)
            : base(r => r.RenteeId == renteeId &&
                        r.rentalRequestStatus == RequestStatus.Completed)
        { }
    }
}
