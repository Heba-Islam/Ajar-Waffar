using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.ItemDTOs
{
    public record ItemResponseDTO(
    int Id,
    string Name,
    string? Description,
    decimal Price,
    decimal Insurance,
    string Condition,
    string RentUnit,
    bool IsAvailable,
    decimal AverageRate,
    IEnumerable<string> ImageUrls,
    string CategoryName,
    string OwnerName,
    string? OwnerPictureUrl,
    string? City 
);
}
