using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Entities.ItemModule.Enums;
using Ajar_Waffer.Domain.Entities.ReviewModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.ItemModule
{


    public class Item : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; }
        public decimal Insurance { get; set; }
        public bool IsAvailable { get; set; } = true;
        public ItemCondition Condition { get; set; } = default!;
        public decimal AverageRate { get; set; } = 0;

        public string RentUnit { get; set; } = default!;

        public string? ImageUrl { get; set; }
        public string? ImagePublicId { get; set; }

        #region Navigation Properties
        public string OwnerId { get; set; } = default!;
        public ApplicationUser Owner { get; set; } = default!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = default!;
        public ICollection<Review> Reviews { get; set; } = [];
        #endregion
    }
}
