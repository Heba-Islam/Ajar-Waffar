using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Shared.DTOs.RentalRequestDTOs
{
    public record CreateARequestDTO(
    int ItemId,
    IEnumerable<string> ItemImages,  
    string ItemCondition,            
    string ItemName,                  
    decimal ItemRate,                 
    decimal Price,                    
    decimal Insurance,                
    string RentUnit,                  
    DateOnly FromDate,                
    DateOnly ToDate,                  
    string UserName,                  
    string PhoneNumber,               
    string Governorate,               
    string City,                      
    string Street,                    
    string Email,                     
    bool AgreeToTerms                 
    
);
}
