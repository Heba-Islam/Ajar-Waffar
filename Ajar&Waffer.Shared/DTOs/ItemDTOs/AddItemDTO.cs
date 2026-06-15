using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.ItemDTOs
{
    public record AddItemDTO
    {
        public string Name { get; init; } = null!;
        public string? OwnerId { get; init; }
        public string Description { get; init; } = null!;
        public decimal Price { get; init; }
        public decimal Insurance { get; init; }
        public string Condition { get; init; } = null!;
        public string RentUnit { get; init; } = null!;
        public string CategoryName { get; init; } = null!;
        public IEnumerable<IFormFile>? Images { get; init; }
        public bool IsAvailable { get; init; }

    }
}
