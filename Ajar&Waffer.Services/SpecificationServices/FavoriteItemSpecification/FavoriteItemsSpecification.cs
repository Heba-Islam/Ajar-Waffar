using Ajar_Waffer.Domain.Entities.FavoriteItemModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.FavoriteItemSpecification
{
    public class FavoriteItemsSpecification : BaseSpecification<FavoriteItem, int>
    {
        // Get all favorites for a user (with pagination)
        public FavoriteItemsSpecification(string userId, int pageIndex, int pageSize)
            : base(f => f.UserId == userId)
        {
            AddInclude(f => f.Item);
            AddInclude(f => f.Item.Images);
            AddInclude(f => f.Item.Category);
            AddOrderByDescending(f => f.AddedAt);
            ApplyPaging(pageIndex, pageSize);
        }

        // Check if a specific item is favorited by a user
        public FavoriteItemsSpecification(string userId, int itemId)
            : base(f => f.UserId == userId && f.ItemId == itemId)
        { }

        // Count
        public FavoriteItemsSpecification(string userId)
            : base(f => f.UserId == userId)
        { }
    }
}
