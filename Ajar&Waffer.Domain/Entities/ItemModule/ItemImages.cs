using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.ItemModule
{
    public class ItemImages : BaseEntity<int>
    {
        public string Url { get; set; } = default!;
        public string PublicId { get; set; } = default!;

        public int ItemId { get; set; }
        public Item Item { get; set; } = default!;
    }
}
