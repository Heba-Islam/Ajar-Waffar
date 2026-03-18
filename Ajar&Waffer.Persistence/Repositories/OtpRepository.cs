using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Persistence.Repositories
{
    public class OtpRepository : IOtpRepository
    {
        private readonly Ajar_WafferDbContext _context;
        public OtpRepository(Ajar_WafferDbContext context) => _context = context;

        public async Task AddAsync(OtpCode otpCode) =>
            await _context.OtpCodes.AddAsync(otpCode);

        public async Task<OtpCode?> GetLatestByEmailAsync(string email) =>
            await _context.OtpCodes
                .Where(o => o.Email == email && !o.IsUsed)
                .OrderByDescending(o => o.CreatedAt)
                .FirstOrDefaultAsync();

        public async Task InvalidateAllForEmailAsync(string email)
        {
            var otps = await _context.OtpCodes
                .Where(o => o.Email == email && !o.IsUsed)
                .ToListAsync();
            foreach (var otp in otps) otp.IsUsed = true;
        }

        public async Task<int> SaveChangesAsync() =>
            await _context.SaveChangesAsync();
    }
}
