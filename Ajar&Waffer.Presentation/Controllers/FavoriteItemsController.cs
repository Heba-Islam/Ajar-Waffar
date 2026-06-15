using Ajar_Waffer.ServicesAbstraction;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Presentation.Controllers
{
    [Authorize]
    public class FavoriteItemsController : ApiBaseController
    {
        private readonly IFavoriteItemService _service;

        public FavoriteItemsController(IFavoriteItemService service)
            => _service = service;

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET api/favoriteitems?pageIndex=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetFavorites(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _service.GetUserFavoritesAsync(UserId, pageIndex, pageSize);
            return HandleResult(result);
        }

        // POST api/favoriteitems/toggle/5
        [HttpPost("toggle/{itemId:int}")]
        public async Task<IActionResult> Toggle(int itemId)
        {
            var result = await _service.ToggleFavoriteAsync(UserId, itemId);
            return HandleResult(result);
        }

        // GET api/favoriteitems/check/5
        [HttpGet("check/{itemId:int}")]
        public async Task<IActionResult> Check(int itemId)
        {
            var result = await _service.IsFavoriteAsync(UserId, itemId);
            return HandleResult(result);
        }
    }
}
