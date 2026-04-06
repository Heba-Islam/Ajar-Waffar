using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.RentalRequestDTOs
{
    public record CreateARequestDTO(
    int ItemId,             
    DateOnly FromDate,                
    DateOnly ToDate,       
    int Duration,
    bool AgreeToTerms                 
    
);
}
