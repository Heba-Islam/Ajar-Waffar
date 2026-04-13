using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.RentalRequestDTOs
{
    public record RentalRequestSummaryDTO
    {
        public int RequestId { get; init; }
        public int ItemId { get; init; }
        public IEnumerable<string> ItemImages { get; init; } = null!;
        public string ItemName { get; init; } = null!;
        public string ItemCondition { get; init; } = null!;
        public string AvrageRate { get; init; } = null!;
        public string Status { get; init; } = null!;


        public DateOnly FromDate { get; init; }
        public DateOnly ToDate { get; init; }
        public int? TimeLeftInDays { get; init; }


        public decimal Price { get; init; }
        public decimal Insurance { get; init; }
        public string RentUnit { get; init; } = null!;
        public decimal TotalPrice { get; init; }


        public string OwnerId { get; init; } = null!;
        public string OwnerName { get; init; } = null!;
        public string Email { get; init; } = null!;
        public string PhoneNumber { get; init; } = null!;
        public string Governorate { get; init; } = null!;
        public string City { get; init; } = null!;
        public string Street { get; init; } = null!;
    }

}
