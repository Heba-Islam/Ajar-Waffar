using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.RentalRequestDTOs
{
    public record RentalRequestDetailsDTO
    {
        public int RentalRequestId { get; init; }
        public int ItemId { get; init; }
        public IEnumerable<string> ItemImages { get; init; } = null!;
        public string ItemCondition { get; init; } = null!;
        public string ItemName { get; init; } = null!;
        public decimal ItemRate { get; init; }

        public DateOnly FromDate { get; init; }
        public DateOnly ToDate { get; init; }

        #region Rentee details
        public string RenteeId { get; init; } = null!;
        public string RenteeName { get; init; } = null!;
        public string Governorate { get; init; } = null!;
        public string City { get; init; } = null!;
        public string Street { get; init; } = null!;
        public string PhoneNumber { get; init; } = null!;
        public string Email { get; init; } = null!;
        #endregion

        #region owner details
        public string OwnerId { get; init; } = null!;
        public string OwnerName { get; init; } = null!;

        #endregion
        public decimal Price { get; init; }
        public decimal Insurance { get; init; }
        public string RentUnit { get; init; } = null!;
        public decimal TotalPrice { get; init; }

        public string Status { get; init; } = null!;
    }
}
