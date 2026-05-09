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
    public class ItemSpecifications :BaseSpecification<Item,int>
    {
        public ItemSpecifications(ItemQueryParams p)
        : base(i =>
            (string.IsNullOrEmpty(p.Search) || i.Name.ToLower().Contains(p.Search.ToLower())) &&
            (!p.CategoryId.HasValue || i.CategoryId == p.CategoryId) &&
            (!p.IsAvailable.HasValue || i.IsAvailable == p.IsAvailable) &&
            (string.IsNullOrEmpty(p.Condition) || i.Condition == Enum.Parse<ItemCondition>(p.Condition)) &&
            (string.IsNullOrEmpty(p.OwnerId) || i.OwnerId == p.OwnerId) &&
            (string.IsNullOrEmpty(p.Governorate) || (i.Owner.Address != null && i.Owner.Address.Governorate == p.Governorate))
        )
        {
            AddInclude(i => i.Category);
            AddInclude(i => i.Owner);
            AddInclude(i => i.Owner.Address!);
            AddInclude(i => i.Images);
            AddInclude(i => i.Reviews);
            AddInclude("Reviews.Author");        // ✅ nested
            AddInclude("Reviews.ReviewedUser");  // ✅ nested nullable

            // Sorting

            switch (p.Sort)
            {
                case ItemSortingOptions.PriceAsc:
                    AddOrderBy(i => i.Price);
                    break;
                case ItemSortingOptions.PriceDesc:
                    AddOrderByDescending(i => i.Price);
                    break;
                case ItemSortingOptions.RateDesc:
                    AddOrderByDescending(i => i.AverageRate);
                    break;
                case ItemSortingOptions.Name:
                    AddOrderBy(i => i.Name);
                    break;
                case ItemSortingOptions.RateAsc:
                    AddOrderBy(i => i.AverageRate);
                    break;
                default:
                    AddOrderByDescending(i => i.AverageRate);
                    break;
            }

            // Paging
            ApplyPaging(p.PageIndex, p.PageSize);
        }
    }
    public class ItemByIdSpecification : BaseSpecification<Item,int>
    {
        public ItemByIdSpecification(int id)
            : base(i => i.Id == id)
        {
            AddInclude(i => i.Category);
            AddInclude(i => i.Owner);
            AddInclude(i => i.Owner.Address!);
            AddInclude(i => i.Images);
            AddInclude(i => i.Reviews);
            AddInclude("Reviews.Author");        // ✅ nested
            AddInclude("Reviews.ReviewedUser");

        }
    }
}
