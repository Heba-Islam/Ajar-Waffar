using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.CategoryDTOs;
using Ajar_Waffer.Shared.DTOs.ItemDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IItemService
    {
        Task<Result<PaginatedResult<ItemResponseDTO>>> GetAllItemsAsync(ItemQueryParams p , string? userId = null);
        Task<Result<ItemResponseDTO>> GetItemByIdAsync(int id);
        Task<Result<ItemResponseDTO>> AddItemAsync(AddItemDTO request, string ownerId);
        Task<Result<ItemResponseDTO>> UpdateItemAsync(int id, UpdateItemDTO request, string requesterId);
        Task<Result<bool>> DeleteItemAsync(int id, string requesterId);
        Task<Result<bool>> ToggleAvailabilityAsync(int id, string requesterId);
        Task<Result<PaginatedResult<ItemResponseDTO>>> GetMyListingsAsync(ItemQueryParams p, string ownerId);
        Task<Result<IEnumerable<CategoryResponseDTO>>> GetAllCategoriesAsync();

        Task UpdateAverageRateAsync(int itemId);

        Task<Result<PriceSuggestionResponseDTO>> SuggestPriceAsync(SuggestPriceRequestDTO request);
    }
}
