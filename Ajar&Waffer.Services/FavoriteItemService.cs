using Ajar_Waffer.Domain.Entities.FavoriteItemModule;
using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Services.SpecificationServices.FavoriteItemSpecification;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.FavoriteItemDTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class FavoriteItemService : IFavoriteItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FavoriteItemService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<PaginatedResult<FavoriteItemResponse>>> GetUserFavoritesAsync(string userId, int pageIndex, int pageSize)
        {
            var repo = _unitOfWork.GetRepository<FavoriteItem, int>();

            var spec = new FavoriteItemsSpecification(userId, pageIndex, pageSize);
            var countSpec = new FavoriteItemsSpecification(userId);

            var favorites = await repo.GetAllAsync(spec);
            var totalCount = await repo.CountAsync(countSpec);

            var mapped = _mapper.Map<IEnumerable<FavoriteItemResponse>>(favorites);

            var paginated = new PaginatedResult<FavoriteItemResponse>(
                pageIndex, pageSize, totalCount, mapped);

            return Result<PaginatedResult<FavoriteItemResponse>>
                .Success(paginated, "تم جلب المفضلة بنجاح", "Favorites fetched successfully");
        }

        public async Task<Result<bool>> ToggleFavoriteAsync(string userId, int itemId)
        {
            var repo = _unitOfWork.GetRepository<FavoriteItem, int>();
            var itemRepo = _unitOfWork.GetRepository<Item, int>();

            // تأكد إن الأيتم موجود
            var item = await itemRepo.GetByIdAsync(itemId);
            if (item is null)
                return Result<bool>.Failure(
                    [Error.NotFound(ErrorCodes.ItemNotFound, "العنصر غير موجود", "Item not found")],
                    "العنصر غير موجود", "Item not found", 404);

            var spec = new FavoriteItemsSpecification(userId, itemId);
            var existing = await repo.GetByIdAsync(spec);

            if (existing is not null)
            {
                repo.Delete(existing);
                await _unitOfWork.SaveChangesAsync();
                return Result<bool>.Success(false, "تم الحذف من المفضلة", "Removed from favorites");
            }

            var favorite = new FavoriteItem { UserId = userId, ItemId = itemId };
            await repo.AddAsync(favorite);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true, "تم الإضافة للمفضلة", "Added to favorites", 201);
        }

        public async Task<Result<bool>> IsFavoriteAsync(string userId, int itemId)
        {
            var repo = _unitOfWork.GetRepository<FavoriteItem, int>();
            var spec = new FavoriteItemsSpecification(userId, itemId);
            var exists = await repo.GetByIdAsync(spec);

            return Result<bool>.Success(
                exists is not null,
                exists is not null ? "موجود في المفضلة" : "غير موجود في المفضلة",
                exists is not null ? "Is in favorites" : "Not in favorites");
        }
    }
}
