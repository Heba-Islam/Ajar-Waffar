using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.RequestSpecification
{
    public class RequestsSentSpecification : BaseSpecification<RentalRequest,int>
    {
        public RequestsSentSpecification(string renteeId)
        : base(r => r.RenteeId == renteeId)
        {
            AddInclude(r => r.Item);
            AddInclude(r => r.Rentee);
            AddInclude(r => r.Item.Images);

            AddOrderByDescending(r => r.CreatedAt);
        }
    }
}
