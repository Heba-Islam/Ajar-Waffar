using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Entities.ReviewModule;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.DTOs.ReviewDTOs;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Ajar_Waffer.API.Pages.Admin.Users;

[Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme, Roles = "Admin")]
public class DetailsModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IReviewService reviewService;

    public DetailsModel(UserManager<ApplicationUser> userManager, IReviewService reviewService)
    {
        _userManager = userManager;
        this.reviewService = reviewService;
    }

    public ApplicationUser? UserDetails { get; set; }
    public IList<string> Roles { get; set; } = [];
    public IReadOnlyList<ReviewResponseDTO>? Reviews { get; set; } = [];

    public async Task<IActionResult> OnGetAsync(string id)
    {
        if (string.IsNullOrEmpty(id))
            return NotFound();

        UserDetails = await _userManager.FindByIdAsync(id);

        UserDetails = await _userManager.Users
        .Include(u => u.Address)
        .FirstOrDefaultAsync(u => u.Id == id);

        if (UserDetails is null)
            return NotFound();
        var result = await reviewService.GetReviewsAboutUserAsync(id);
        if (result.IsSuccess)
            Reviews = result.Data;


        Roles = await _userManager.GetRolesAsync(UserDetails);
        Roles.Add("User");

        return Page();
    }

    public async Task<IActionResult> OnPostToggleStatusAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound();

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        return RedirectToPage(new { id });
    }
}