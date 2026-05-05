using Ajar_Waffer.Domain.Entities.ReportModule;
using Ajar_Waffer.Domain.Entities.ReportModule.enums;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Ajar_Waffer.API.Pages.Admin.Reports;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly Ajar_WafferDbContext _context;
    private const int PageSize = 10;

    public IndexModel(Ajar_WafferDbContext context)
    {
        _context = context;
    }

    public List<Report> Reports { get; set; } = [];

    public string Filter { get; set; } = "all";   // report type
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

        var query = _context.Reports
            .Include(r => r.Reporter)
            .Include(r => r.ReportedUser)
            .Include(r => r.Attachments)
            .AsQueryable();

        // 🔍 SEARCH
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(r =>
                r.Reporter.FirstName.Contains(search) ||
                r.Reporter.LastName.Contains(search) ||
                r.Reporter.Email!.Contains(search));
        }

        // 🔥 FILTER (SAFE ENUM HANDLING)
        if (filter != "all" &&
            Enum.TryParse<ReportType>(filter, out var parsedType))
        {
            query = query.Where(r => r.Type == parsedType);
        }

        TotalCount = await query.CountAsync();
        TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

        Reports = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
    }

    // 🗑 DELETE REPORT
    public async Task<IActionResult> OnPostDeleteAsync(int reportId)
    {
        var report = await _context.Reports
            .Include(r => r.Attachments)
            .FirstOrDefaultAsync(r => r.Id == reportId);

        if (report is null)
            return NotFound();

        _context.Reports.Remove(report);
        await _context.SaveChangesAsync();

        return RedirectToPage(new { filter = Filter, search = Search });
    }
}