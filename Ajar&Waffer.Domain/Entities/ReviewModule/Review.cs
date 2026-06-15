using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Entities.ItemModule;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.ReviewModule
{
    public class Review : BaseEntity<int>
    {
        public string ReviewText { get; set; } = default!;
        [Column(TypeName = "decimal(8,2)")]
        public decimal Rate { get; set;}
        public DateTime CreateAt { get; set; }
        public int ReviewType { get; set; }

        #region Navigation Properties
        public Item Item { get; set; } = default!;
        public int ItemId { get; set; }


        public ApplicationUser Author { get; set; } = default!;
        public string AuthorId { get; set; } = default!;



        public string? ReviewedUserId { get; set; }
        public ApplicationUser? ReviewedUser { get; set; }
        #endregion
    }
}
