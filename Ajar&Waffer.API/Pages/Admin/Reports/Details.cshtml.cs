using Ajar_Waffer.Domain.Entities.ReportModule;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Ajar_Waffer.API.Pages.Admin.Reports;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
public class DetailsModel : PageModel
{
    private readonly Ajar_WafferDbContext _context;

    public DetailsModel(Ajar_WafferDbContext context)
    {
        _context = context;
    }

    public Report? ReportDetails { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        ReportDetails = await _context.Reports
            .Include(r => r.Reporter)
            .Include(r => r.ReportedUser)
            .Include(r => r.Attachments)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (ReportDetails is null)
            return NotFound();

        return Page();
    }

    // 🗑 DELETE REPORT (Admin moderation)
    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var report = await _context.Reports
            .Include(r => r.Attachments)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (report is null)
            return NotFound();

        _context.Reports.Remove(report);
        await _context.SaveChangesAsync();

        return RedirectToPage("/Admin/Reports/Index");
    }
}