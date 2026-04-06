using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.RentalRequestDTOs
{
    public record  RentalRequestDetailsDTO
    (
    int ItemId,
    IEnumerable<string> ItemImages,
    string ItemCondition,
    string ItemName,
    decimal ItemRate,

    DateOnly FromDate,
    DateOnly ToDate,

    string UserName,
    string Governorate,
    string City,
    string Street,
    string PhoneNumber,
    string Email,

    decimal Price,
    decimal Insurance,
    string RentUnit,
    decimal TotalPrice
        );
}
