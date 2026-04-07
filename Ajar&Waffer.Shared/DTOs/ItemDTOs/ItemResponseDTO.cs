using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ajar_Waffer.Shared.DTOs.ReviewDTOs;
using Microsoft.AspNetCore.Http;


namespace Ajar_Waffer.Shared.DTOs.ItemDTOs
{
    public record ItemResponseDTO
    {
        public int Id { get; init; }
        public string Name { get; init; } = default!;
        public string? Description { get; init; }
        public decimal Price { get; init; }
        public decimal Insurance { get; init; }
        public string Condition { get; init; } = default!;
        public string RentUnit { get; init; } = default!;
        public bool IsAvailable { get; init; }
        public IEnumerable<string> ItemImages { get; init; } = default!;
        public string CategoryName { get; init; } = default!;
        public string OwnerName { get; init; } = default!;
        public string? OwnerPictureUrl { get; init; }
        public string OwnerId { get; init; } = default!;
        public string? City { get; init; }
        public decimal AverageRate { get; init; }
    }
}
