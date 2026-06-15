using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Ajar_Waffer.API.Pages.Admin.Products;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
public class DetailsModel : PageModel
{
    private readonly Ajar_WafferDbContext _context;

    public DetailsModel(Ajar_WafferDbContext context)
    {
        _context = context;
    }

    public Item? ItemDetails { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        ItemDetails = await _context.Items
            .Include(i => i.Images)
            .Include(i => i.Owner)
            .Include(i => i.Category)
            .Include(i => i.Reviews)
                .ThenInclude(r => r.Author)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (ItemDetails is null)
            return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostToggleAvailabilityAsync(int id)
    {
        var item = await _context.Items.FindAsync(id);
        if (item is null) return NotFound();

        item.IsAvailable = !item.IsAvailable;
        await _context.SaveChangesAsync();

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var item = await _context.Items
            .Include(i => i.Images)
            .FirstOrDefaultAsync(i => i.Id == id);

        if (item is null) return NotFound();

        _context.Items.Remove(item);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Admin/Products/Index");
    }
}
