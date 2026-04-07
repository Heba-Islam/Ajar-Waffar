using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.ItemDTOs
{
    public record AddItemDTO(
       string Name,
       string ? OwnerId,
       string Description,
       decimal Price,
       decimal Insurance,
       string Condition,
       string RentUnit,
       string CategoryName,
       IEnumerable<IFormFile>? Images,
       string? City,
        bool IsAvailable

    );
}
