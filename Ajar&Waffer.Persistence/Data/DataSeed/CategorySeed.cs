using Ajar_Waffer.Domain.Entities.ItemModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Persistence.Data.DataSeed
{
    public static class CategorySeed
    {
        public static List<Category> GetCategories() =>
        [
            new Category {Name = "Electronics" },
            new Category { Name = "Home Appliances" },
            new Category { Name = "Baby Gear" },
            new Category { Name = "Books" },
            new Category { Name = "Travel Gear" }

    ];
    }
}
