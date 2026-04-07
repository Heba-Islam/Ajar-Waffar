using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.RentalRequestDTOs
{
    public record RentalRequestSummaryDTO
    {
        public int ItemId { get; init; }
        public IEnumerable<string> ItemImages { get; init; } = default!;
        public string ItemName { get; init; } = default!;
        public string Name { get; init; } = default!;
        public DateOnly FromDate { get; init; }
        public DateOnly ToDate { get; init; }
        public decimal TotalPrice { get; init; }
        public int? TimeLeftInDays { get; init; }
    }

    public record OwnerRequestSummaryDTO
    {
        public int ItemId { get; init; }
        public IEnumerable<string> ItemImages { get; init; } = default!;
        public string ItemName { get; init; } = default!;
        public string Name { get; init; } = default!;
        public DateOnly FromDate { get; init; }
        public DateOnly ToDate { get; init; }
        public decimal TotalPrice { get; init; }
        public int? TimeLeftInDays { get; init; }
    }

}
