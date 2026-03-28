using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.ItemModule
{
    public class Category:BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public ICollection<Item> Items { get; set; } = [];

    }
}
