using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.RentalRequestDTOs
{
    public record  RentalRequestResponseDTO
    (
        int Id,
    DateTime FromDate,
    DateTime ToDate,
    decimal TotalPrice,
    string Status,
    DateTime CreatedAt,

    int ItemId,
    string ItemName,
    string RenteeId,
    string RenteeName,

    string OwnerId,
    string OwnerName,

    IEnumerable<string> ItemImages,
    string? ItemCity,

    string? Governorate,
    string? City,
    string? Street
        );
}
