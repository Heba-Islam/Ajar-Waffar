using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.ItemModule.Enums;
using System;

namespace Ajar_Waffer.Services.SpecificationServices.ItemSpecification
{
    public class ComparableItemsSpecification : BaseSpecification<Item, int>
    {
        public ComparableItemsSpecification(int categoryId, ItemCondition condition)
            : base(i => i.CategoryId == categoryId && i.Condition == condition)
        {
        }

        public ComparableItemsSpecification(int categoryId)
            : base(i => i.CategoryId == categoryId)
        {
        }
    }
}