using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared
{
    public class ItemQueryParams
    {


        // Search
        public string? Search { get; set; }

        // Filters
        public int? CategoryId { get; set; }
        public bool? IsAvailable { get; set; }
        public string? Condition { get; set; }
        public string? OwnerId { get; set; }
        public string? Governorate { get; set; }


        public ItemSortingOptions? Sort { get; set; }

        private const int MaxPageSize = 20;
        public int PageIndex { get; set; } = 1;
        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
    }
}
