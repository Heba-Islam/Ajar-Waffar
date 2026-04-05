using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Ajar_Waffer.API.Pages.Admin.Products;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly Ajar_WafferDbContext _context;
    private const int PageSize = 10;

    public IndexModel(Ajar_WafferDbContext context)
    {
        _context = context;
    }

    public List<Item> Items { get; set; } = [];
    public string Filter { get; set; } = "all";
    public string Search { get; set; } = string.Empty;
    public int TotalCount { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }

    public async Task OnGetAsync(
        [FromQuery] string filter = "all",
        [FromQuery] string search = "",
        [FromQuery] int page = 1)
    {
        Filter = filter;
        Search = search;
        CurrentPage = page;

        var query = _context.Items
            .Include(i => i.Images)
            .Include(i => i.Owner)
            .Include(i => i.Category)
            .AsQueryable();

        // Search
        if (!string.IsNullOrEmpty(search))
            query = query.Where(i =>
                i.Name.Contains(search) ||
                i.Owner.FirstName.Contains(search) ||
                i.Owner.LastName.Contains(search));

        // Filter
        query = filter switch
        {
            "available" => query.Where(i => i.IsAvailable),
            "unavailable" => query.Where(i => !i.IsAvailable),
            _ => query
        };

        TotalCount = await query.CountAsync();
        TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

        Items = await query
            .OrderByDescending(i => i.AverageRate)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostToggleAvailabilityAsync(int itemId)
    {
        var item = await _context.Items.FindAsync(itemId);
        if (item is null) return NotFound();

        item.IsAvailable = !item.IsAvailable;
        await _context.SaveChangesAsync();

        return RedirectToPage(new { filter = Filter, search = Search });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int itemId)
    {
        var item = await _context.Items
            .Include(i => i.Images)
            .FirstOrDefaultAsync(i => i.Id == itemId);

        if (item is null) return NotFound();

        _context.Items.Remove(item);
        await _context.SaveChangesAsync();

        return RedirectToPage(new { filter = Filter, search = Search });
    }
}
