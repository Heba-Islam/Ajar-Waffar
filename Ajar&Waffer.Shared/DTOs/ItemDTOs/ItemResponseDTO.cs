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
        #region item data
        public int Id { get; init; }
        public string Name { get; init; } = null!;
        public string Description { get; init; } = null!;
        public decimal Price { get; init; }
        public decimal Insurance { get; init; }
        public string Condition { get; init; } = null!;
        public string RentUnit { get; init; } = null!;
        public bool IsAvailable { get; init; }
        public IEnumerable<string> ItemImages { get; init; } = null!;
        public string CategoryName { get; init; } = null!;
        public decimal AverageRate { get; init; }
        public bool IsFavourite { get; set; } = false;

        #endregion

        #region owner info for public view
        public string OwnerName { get; init; } = null!;
        public string? OwnerPictureUrl { get; init; }
        public string OwnerPhoneNumber { get; init; } = null!;
        public string OwnerEmail { get; init; }= null!;
        public string OwnerId { get; init; } = null!;
        public decimal OwnerRating { get; init; }
        public string Governorate { get; init; } = default!;
        public DateTime OwnerCreatedAt { get; init; }
        public int NumberOfReviews { get; init; }
        public IEnumerable<ReviewResponseDTO> Reviews { get; init; } = default!;


        #endregion
    }
}
