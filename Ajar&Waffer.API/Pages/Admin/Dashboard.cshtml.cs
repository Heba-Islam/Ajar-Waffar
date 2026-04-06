using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Ajar_Waffer.ServicesAbstraction;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Ajar_Waffer.API.Pages.Admin;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]

public class DashboardModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IItemService _itemService;

    public DashboardModel(UserManager<ApplicationUser> userManager, IItemService itemService)
    {
        _userManager = userManager;
        _itemService = itemService;
    }

    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int InactiveUsers { get; set; }
    public int VerifiedUsers { get; set; }

    // هتربطهم لما تعمل Products و Orders
    public int ActiveProducts { get; set; } = 0;
    public int TodayOrders { get; set; } = 0;

    public List<ApplicationUser> RecentUsers { get; set; } = [];

    public async Task OnGetAsync()
    {
        TotalUsers = await _userManager.Users.CountAsync();
        ActiveUsers = await _userManager.Users.CountAsync(u => u.IsActive);
        InactiveUsers = await _userManager.Users.CountAsync(u => !u.IsActive);
        VerifiedUsers = await _userManager.Users.CountAsync(u => u.IsEmailConfirmed);


        RecentUsers = await _userManager.Users
            .OrderByDescending(u => u.CreatedAt)
            .Take(5)
            .ToListAsync();
    }
}
