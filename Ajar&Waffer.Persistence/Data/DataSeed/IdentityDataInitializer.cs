using Ajar_Waffer.Domain.Entities.IdentityModule;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Persistence.Data.DataSeed
{
    public class IdentityDataInitializer : IDataIntializer
    {
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<IdentityDataInitializer> _logger;

        public IdentityDataInitializer(RoleManager<IdentityRole> roleManager,
            UserManager<ApplicationUser> userManager,
            ILogger<IdentityDataInitializer> logger)
        {
            _roleManager = roleManager;
            _userManager = userManager;
            _logger = logger;
        }

        public async Task InitializeAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                }
                
                var users = new List<ApplicationUser>
                {
                    new() { FirstName="Raghad", LastName="Nour", UserName="RaghadNour", Email="Raghad@gmail.com", PhoneNumber="01234567890"},
                    new() { FirstName= "Heba", LastName= "Islam", UserName="HebaIslam", Email="Heba@gmail.com", PhoneNumber="01987654321"},
                    new() { FirstName= "Nourhan", LastName="Hamdi", UserName="NourhanHamdi", Email="Nourhan@gmail.com", PhoneNumber="01987651234"}
                };
                foreach (var user in users)
                {
                    var existingUser = await _userManager.FindByEmailAsync(user.Email!);

                    if (existingUser == null)
                    {
                        await _userManager.CreateAsync(user, "P@ssw0rd");
                        await _userManager.AddToRoleAsync(user, "Admin");
                    }
                    else
                    {
                        // ✅ لو موجود بس EmailConfirmed = false — عدّله
                        if (!existingUser.EmailConfirmed)
                        {
                            existingUser.EmailConfirmed = true;
                            existingUser.IsActive = true;
                            existingUser.IsEmailConfirmed = true;
                            await _userManager.UpdateAsync(existingUser);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while seeding identity data.");
            }
        }
    }
    
}
