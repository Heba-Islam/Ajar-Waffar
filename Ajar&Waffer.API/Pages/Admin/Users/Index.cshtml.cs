using Ajar_Waffer.Domain.Entities.IdentityModule;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Ajar_Waffer.API.Pages.Admin.Users;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]

public class IndexModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private const int PageSize = 10;

    public IndexModel(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public List<ApplicationUser> Users { get; set; } = [];
    public string Filter { get; set; } = "all";
    public string Search { get; set; } = string.Empty;
    public int TotalCount { get; set; }
    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; }

    public async Task OnGetAsync([FromQuery] string filter = "all",
    [FromQuery] string search = "",
    [FromQuery] int page = 1)
    {
        Filter = filter;
        Search = search;
        CurrentPage = page;

        var query = _userManager.Users.AsQueryable();

        // Search — بيدور في FirstName + LastName + Email
        if (!string.IsNullOrEmpty(search))
            query = query.Where(u =>
                u.FirstName.Contains(search) ||
                u.LastName.Contains(search) ||
                u.Email!.Contains(search));

        // Filter
        query = filter switch
        {
            "active" => query.Where(u => u.IsActive),
            "inactive" => query.Where(u => !u.IsActive),
            "verified" => query.Where(u => u.IsEmailConfirmed),    // ✅ IsEmailConfirmed مش IsEmailVerified
            "admin" => query.Where(u => _userManager.GetUsersInRoleAsync("Admin").Result.Select(x => x.Id).Contains(u.Id)),
            _ => query
        };

        TotalCount = await query.CountAsync();
        TotalPages = (int)Math.Ceiling(TotalCount / (double)PageSize);

        //throw new Exception($"Page={page}, PageSize={PageSize}, TotalCount={TotalCount}, TotalPages={TotalPages}, Skip={(page - 1) * PageSize}");

        Users = await query
            .OrderByDescending(u => u.CreatedAt)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostToggleStatusAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return NotFound();

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        return RedirectToPage(new { filter = Filter, search = Search });
    }
}
