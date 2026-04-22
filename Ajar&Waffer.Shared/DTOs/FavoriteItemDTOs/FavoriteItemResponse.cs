using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.FavoriteItemDTOs
{
    public class FavoriteItemResponse
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public decimal Price { get; set; }
        public decimal Insurance { get; set; }
        public bool IsAvailable { get; set; }
        public string Condition { get; set; } = default!;
        public decimal AverageRate { get; set; }
        public string RentUnit { get; set; } = default!;
        public string CategoryName { get; set; } = default!;
        public string OwnerName { get; set; } = default!;
        public List<string> ImageUrls { get; set; } = [];
        public DateTime AddedAt { get; set; }
    }
}
