using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Ajar_Waffer.API.Pages.Admin.Orders;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly Ajar_WafferDbContext _context;
    private const int PageSize = 10;

    public IndexModel(Ajar_WafferDbContext context)
    {
        _context = context;
    }

    public List<RentalRequest> Orders { get; set; } = [];
    public string Filter { get; set; } = "all";
    public string Search { get; set; } = string.Empty;
    public int TotalCount { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }

    // Stats
    public int PendingCount { get; set; }
    public int ApprovedCount { get; set; }
    public int CompletedCount { get; set; }
    public int RejectedCount { get; set; }

    public async Task OnGetAsync(
        [FromQuery] string filter = "all",
        [FromQuery] string search = "",
        [FromQuery] int page = 1)
    {
        Filter = filter;
        Search = search;
        CurrentPage = page;

        var allOrders = _context.RentalRequests
            .Include(r => r.Item)
                .ThenInclude(i => i.Images)
            .Include(r => r.Item.Owner)
            .Include(r => r.Rentee)
            .AsQueryable();

        // Stats
        PendingCount = await allOrders.CountAsync(r => r.rentalRequestStatus == RequestStatus.Pending);
        ApprovedCount = await allOrders.CountAsync(r => r.rentalRequestStatus == RequestStatus.Approved);
        CompletedCount = await allOrders.CountAsync(r => r.rentalRequestStatus == RequestStatus.Completed);
        RejectedCount = await allOrders.CountAsync(r => r.rentalRequestStatus == RequestStatus.Rejected);

        var query = allOrders;

        // Search
        if (!string.IsNullOrEmpty(search))
            query = query.Where(r =>
                r.Item.Name.Contains(search) ||
                r.Rentee.FirstName.Contains(search) ||
                r.Rentee.LastName.Contains(search) ||
                r.Item.Owner.FirstName.Contains(search));

        // Filter
        query = filter switch
        {
            "pending" => query.Where(r => r.rentalRequestStatus == RequestStatus.Pending),
            "approved" => query.Where(r => r.rentalRequestStatus == RequestStatus.Approved),
            "completed" => query.Where(r => r.rentalRequestStatus == RequestStatus.Completed),
            "rejected" => query.Where(r => r.rentalRequestStatus == RequestStatus.Rejected),
            _ => query
        };

        TotalCount = await query.CountAsync();
        TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

        Orders = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
    }
}
