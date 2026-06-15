using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Ajar_Waffer.API.Pages.Admin.Orders;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
public class DetailsModel : PageModel
{
    private readonly Ajar_WafferDbContext _context;

    public DetailsModel(Ajar_WafferDbContext context)
    {
        _context = context;
    }

    public RentalRequest? OrderDetails { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        OrderDetails = await _context.RentalRequests
            .Include(r => r.Item)
                .ThenInclude(i => i.Images)
            .Include(r => r.Item.Owner)
                .ThenInclude(o => o.Address)
            .Include(r => r.Item.Category)
            .Include(r => r.Rentee)
                .ThenInclude(u => u.Address)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (OrderDetails is null)
            return NotFound();

        return Page();
    }
}
