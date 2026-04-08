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
        public string OwnerName { get; init; } = null!;
        public string OwnerId { get; init; } = null!;
        public DateOnly FromDate { get; init; }
        public DateOnly ToDate { get; init; }
        public decimal TotalPrice { get; init; }
        public int? TimeLeftInDays { get; init; }

        public string Status { get; init; } = null!;
    }

    public record OwnerRequestSummaryDTO
    {
        public int RequestId { get; init; }
        public int ItemId { get; init; }
        public IEnumerable<string> ItemImages { get; init; } = null!;
        public string ItemName { get; init; } = null!;
        public string RenteeName { get; init; } = null!;
        public string RenteeId { get; init; } = null!;
        public DateOnly FromDate { get; init; }
        public DateOnly ToDate { get; init; }
        public decimal TotalPrice { get; init; }
        public int? TimeLeftInDays { get; init; }
        public string Status { get; init; } = null!;
    }

}
