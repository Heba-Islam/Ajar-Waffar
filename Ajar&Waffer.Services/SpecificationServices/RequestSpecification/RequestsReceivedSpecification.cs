using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.RequestSpecification
{
    public class RequestsReceivedSpecification : BaseSpecification<RentalRequest,int>
    {
        public RequestsReceivedSpecification(string ownerId)
        : base(r => r.Item.OwnerId == ownerId)
        {
            AddInclude(r => r.Item);
            AddInclude(r => r.Rentee);
            AddInclude(r => r.Item.Images);
            AddOrderByDescending(r => r.CreatedAt);
        }
    }
}
