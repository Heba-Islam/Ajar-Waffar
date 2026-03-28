using Ajar_Waffer.Domain.Entities.ItemModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ItemSpecification
{
    public class CategoryByNameSpecification : BaseSpecification<Category, int>
    {
        public CategoryByNameSpecification(string name)
            : base(c => c.Name.ToLower() == name.ToLower())
        {
        }
    }
}
