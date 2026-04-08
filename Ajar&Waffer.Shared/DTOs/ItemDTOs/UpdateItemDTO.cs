using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.ItemDTOs
{
    public record UpdateItemDTO
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public decimal? Price { get; init; }
        public decimal? Insurance { get; init; }
        public string? Condition { get; init; }
        public string? RentUnit { get; init; }
        public string? CategoryName { get; init; }
        public IEnumerable<IFormFile>? Images { get; init; }
        public string? City { get; init; }
        public bool? IsAvailable { get; init; }
    }
}
