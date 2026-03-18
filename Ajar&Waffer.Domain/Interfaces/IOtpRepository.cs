using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Interfaces
{
    public interface IOtpRepository
    {
        Task AddAsync(OtpCode otpCode);
        Task<OtpCode?> GetLatestByEmailAsync(string email);
        Task InvalidateAllForEmailAsync(string email);
        Task<int> SaveChangesAsync();
    }
}
