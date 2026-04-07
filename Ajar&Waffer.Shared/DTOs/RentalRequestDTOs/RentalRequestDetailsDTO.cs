using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.RentalRequestDTOs
{
    public record RentalRequestDetailsDTO
    {
        public int ItemId { get; init; }
        public IEnumerable<string> ItemImages { get; init; } = default!;
        public string ItemCondition { get; init; } = default!;
        public string ItemName { get; init; } = default!;
        public decimal ItemRate { get; init; }

        public DateOnly FromDate { get; init; }
        public DateOnly ToDate { get; init; }

        public string UserName { get; init; } = default!;
        public string Governorate { get; init; } = default!;
        public string City { get; init; } = default!;
        public string Street { get; init; } = default!;
        public string PhoneNumber { get; init; } = default!;
        public string Email { get; init; } = default!;

        public decimal Price { get; init; }
        public decimal Insurance { get; init; }
        public string RentUnit { get; init; } = default!;
        public decimal TotalPrice { get; init; }
    }
}
