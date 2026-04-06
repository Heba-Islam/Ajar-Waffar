using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.RentalRequestDTOs
{
    public record RentalRequestSummaryDTO(
           int ItemId,
           IEnumerable<string> ItemImages,
           string ItemName,
           string Name,
           DateOnly FromDate,
           DateOnly ToDate,
           decimal TotalPrice,
           int? TimeLeftInDays

        );

    public record OwnerRequestSummaryDTO(
          int ItemId,
          IEnumerable<string> ItemImages,
          string ItemName,
          string Name,
          DateOnly FromDate,
          DateOnly ToDate,
          decimal TotalPrice,
          int? TimeLeftInDays

       );

}
