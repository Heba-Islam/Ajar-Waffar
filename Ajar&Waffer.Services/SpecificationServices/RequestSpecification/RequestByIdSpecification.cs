using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.RequestSpecification
{
    public class RequestByIdSpecification : BaseSpecification<RentalRequest,int>
    {
        public RequestByIdSpecification(int id)
        : base(r => r.Id == id)
        {
            AddInclude(r => r.Item);
            AddInclude(r => r.Rentee);
            AddInclude(r => r.Rentee.Address!);


            AddInclude(r => r.Item.Images);
            AddInclude(r => r.Item.Owner);

            AddInclude(r => r.Item.Owner.Address!);

        }
    }
}
