using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using Ajar_Waffer.Persistence.Data.DbContexts;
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
    private readonly Ajar_WafferDbContext _context;

    public DashboardModel(UserManager<ApplicationUser> userManager, Ajar_WafferDbContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    // Users Stats
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int InactiveUsers { get; set; }
    public int VerifiedUsers { get; set; }

    // Products Stats
    public int TotalProducts { get; set; }
    public int AvailableProducts { get; set; }
    public int unavailableProducts { get; set; }

    // Orders Stats
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int ApprovedOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int RejectedOrders { get; set; }

    // Revenue
    public decimal TotalRevenue { get; set; }

    // Recent Data
    public List<ApplicationUser> RecentUsers { get; set; } = [];
    public List<RentalRequest> RecentOrders { get; set; } = [];

    public async Task OnGetAsync()
    {
        // Users
        TotalUsers = await _userManager.Users.CountAsync();
        ActiveUsers = await _userManager.Users.CountAsync(u => u.IsActive);
        InactiveUsers = await _userManager.Users.CountAsync(u => !u.IsActive);
        VerifiedUsers = await _userManager.Users.CountAsync(u => u.IsEmailConfirmed);

        // Products
        TotalProducts = await _context.Items.CountAsync();
        AvailableProducts = await _context.Items.CountAsync(i => i.IsAvailable);
        unavailableProducts = await _context.Items.CountAsync(i => !i.IsAvailable);

        // Orders
        TotalOrders = await _context.RentalRequests.CountAsync();
        PendingOrders = await _context.RentalRequests.CountAsync(r => r.rentalRequestStatus == RequestStatus.Pending);
        ApprovedOrders = await _context.RentalRequests.CountAsync(r => r.rentalRequestStatus == RequestStatus.Approved);
        CompletedOrders = await _context.RentalRequests.CountAsync(r => r.rentalRequestStatus == RequestStatus.Completed);
        RejectedOrders = await _context.RentalRequests.CountAsync(r => r.rentalRequestStatus == RequestStatus.Rejected);

        // Revenue — مجموع الطلبات المكتملة
        TotalRevenue = await _context.RentalRequests
            .Where(r => r.rentalRequestStatus == RequestStatus.Completed)
            .SumAsync(r => r.TotalPrice);

        // Recent Users
        RecentUsers = await _userManager.Users
            .OrderByDescending(u => u.CreatedAt)
            .Take(5)
            .ToListAsync();

        // Recent Orders
        RecentOrders = await _context.RentalRequests
            .Include(r => r.Item)
                .ThenInclude(i => i.Images)
            .Include(r => r.Rentee)
            .Include(r => r.Item.Owner)
            .OrderByDescending(r => r.CreatedAt)
            .Take(5)
            .ToListAsync();
    }
}
