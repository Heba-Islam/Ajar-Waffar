using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Entities.ItemModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.FavoriteItemModule
{
    public class FavoriteItem : BaseEntity<int>
    {
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;

        public int ItemId { get; set; }
        public Item Item { get; set; } = default!;

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
