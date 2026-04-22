using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.FavoriteItemDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IFavoriteItemService
    {
        Task<Result<PaginatedResult<FavoriteItemResponse>>> GetUserFavoritesAsync(
        string userId, int pageIndex, int pageSize);

        Task<Result<bool>> ToggleFavoriteAsync(string userId, int itemId);

        Task<Result<bool>> IsFavoriteAsync(string userId, int itemId);
    }
}
