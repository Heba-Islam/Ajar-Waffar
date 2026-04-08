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
        public string Name { get; init; } = null!;
        public string Description { get; init; } = null!;
        public decimal Price { get; init; }
        public decimal Insurance { get; init; }
        public string Condition { get; init; } =  null!;
        public string RentUnit { get; init; } = null!;
        public bool IsAvailable { get; init; }
        public IEnumerable<string> ItemImages { get; init; } = null!;
        public string CategoryName { get; init; } = null!;
        public string OwnerName { get; init; } = null!;
        public string? OwnerPictureUrl { get; init; }
        public string OwnerId { get; init; } = null!;
        public string Governorate { get; init; } = default!;
        public decimal AverageRate { get; init; } 
    }
}
