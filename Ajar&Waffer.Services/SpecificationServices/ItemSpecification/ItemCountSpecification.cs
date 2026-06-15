using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.ItemModule.Enums;
using Ajar_Waffer.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ItemSpecification
{
    public class ItemCountSpecification : BaseSpecification<Item, int>
    {
        public ItemCountSpecification(ItemQueryParams p)
            : base(i =>
                (string.IsNullOrEmpty(p.Search) || i.Name.ToLower().Contains(p.Search.ToLower())) &&
                (!p.CategoryId.HasValue || i.CategoryId == p.CategoryId) &&
                (!p.IsAvailable.HasValue || i.IsAvailable == p.IsAvailable) &&
                (string.IsNullOrEmpty(p.Condition) || i.Condition == Enum.Parse<ItemCondition>(p.Condition)) &&
                (string.IsNullOrEmpty(p.OwnerId) || i.OwnerId == p.OwnerId) &&
              (string.IsNullOrEmpty(p.Governorate) || (i.Owner.Address != null && i.Owner.Address.Governorate == p.Governorate))
            )
        {
        }
    }
}
