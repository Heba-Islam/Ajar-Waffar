using Ajar_Waffer.Domain.Entities.FavoriteItemModule;
using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.ItemModule.Enums;
using Ajar_Waffer.Domain.Entities.ReviewModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Ajar_Waffer.Services.SpecificationServices.FavoriteItemSpecification;
using Ajar_Waffer.Services.SpecificationServices.ItemSpecification;
using Ajar_Waffer.Services.SpecificationServices.ReviewSpecifications;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.CategoryDTOs;
using Ajar_Waffer.Shared.DTOs.ItemDTOs;
using Ajar_Waffer.Shared.DTOs.RentalRequestDTOs;
using Ajar_Waffer.Shared.Helpers;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class ItemService : IItemService
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _uow;
        private readonly IFileStorageService _fileStorageService;
        private readonly Ajar_WafferDbContext _context;


        public ItemService(IMapper mapper , IUnitOfWork unitOfWork , IFileStorageService fileStorageService , Ajar_WafferDbContext context)
        {
            _mapper = mapper;
            _uow = unitOfWork;
            _fileStorageService = fileStorageService;
            _context = context;

        }
        public async Task<Result<ItemResponseDTO>> AddItemAsync(AddItemDTO request, string ownerId)
        {
            Console.WriteLine($"OwnerId from token: {ownerId}");
            // map Arabic to English first
            var mappedCondition = ArabicMapper.MapCondition(request.Condition);
            var mappedRentUnit = ArabicMapper.MapRentUnit(request.RentUnit);
            var mappedCategory = ArabicMapper.MapCategory(request.CategoryName);

            // validate condition
            if (!Enum.TryParse<ItemCondition>(mappedCondition, out var condition))
                return Result<ItemResponseDTO>.Failure(
                    new List<Error>
                    {
                Error.Validation(
                    ErrorCodes.ValidationError,
                    "حالة المنتج غير صحيحة ، يجب أن تكون : أول استخدام, جديد, مستخدم, أو مستخدم بشدة",
                    "Invalid item condition, must be: BrandNew, New, Used or HeavilyUsed"
                )
                    },
                    "حالة المنتج غير صحيحة",
                    "Invalid item condition"
                );

            // validate rent unit
            if (!Enum.TryParse<RentUnit>(mappedRentUnit, out var rentUnit))
                return Result<ItemResponseDTO>.Failure(
                    new List<Error>
                    {
                Error.Validation(
                    ErrorCodes.ValidationError,
                    "نوع الإيجار غير صحيح يجب أن يكون: يومي, أسبوعي, أو شهري",
                    "Invalid rent unit, must be: Daily, Weekly or Monthly"
                )
                    },
                    "وحدة الإيجار غير صحيحة",
                    "Invalid rent unit"
                );

            // validate category by mapped name
            var categorySpec = new CategoryByNameSpecification(mappedCategory);
            var category = await _uow.GetRepository<Category, int>().GetByIdAsync(categorySpec);

            if (category is null)
                return Result<ItemResponseDTO>.Failure(
                    new List<Error>
                    {
                Error.NotFound(
                    ErrorCodes.CategoryNotFound,
                    "الفئة غير موجودة",
                    "Category not found"
                )
                    },
                    "الفئة غير موجودة",
                    "Category not found",
                    404
                );

            var owner = await _context.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Id == ownerId);
            if(owner is null)
            {
                return Result<ItemResponseDTO>.Failure(
                    new List<Error>
                    {

                    Error.NotFound(
                    ErrorCodes.UserNotFound,
                    "المستخدم غير موجود",
                    "user not found"
                )
                    },
                    "المستخدم غير موجود",
                    "user not found",
                    404
                    );
            }
            if(owner.Address is null)
            {
                return Result<ItemResponseDTO>.Failure(
                    new List<Error>
                    {
                    Error.Validation(ErrorCodes.IncompleteAddress,
                    "عنوان المستخدم غير موجود",
                    "address not found")},
                    "عنوان المستخدم غير موجود","user address not found", 404);
            }
            if (owner.Address.Governorate is null)
            {
                return Result<ItemResponseDTO>.Failure(
                    new List<Error>
                    {
                    Error.Validation(ErrorCodes.IncompleteAddress,
                    "عنوان المستخدم ينقصه المحافظة",
                    "address missing governorate")},
                    "عنوان المستخدم ينقصه المحافظة", "user address missing governorate");
            }


            // build entity
            var item = _mapper.Map<Item>(request);

            item.OwnerId = ownerId;
            item.Condition = condition;
            item.RentUnit = rentUnit.ToString();
            item.CategoryId = category.Id;

            // handle image upload
            if (request.Images is not null && request.Images.Any())
            {
                foreach (var image in request.Images)
                {
                    var uploadResult = await _fileStorageService.UploadImageAsync(image, "items");

                    if (!uploadResult.IsSuccess)
                        return Result<ItemResponseDTO>.Failure(
                            new List<Error>
                            {
                        Error.Failure(
                            "فشل رفع الصورة",
                            "Image upload failed"
                        )
                            },
                            "فشل رفع الصورة",
                            "Image upload failed",
                            500
                        );

                    item.Images.Add(new ItemImages
                    {
                        Url = uploadResult.Data!.Url!,
                        PublicId = uploadResult.Data!.PublicId!
                    });
                }
            }
            else
            {
                return Result<ItemResponseDTO>.Failure(
                    new List<Error>
                    {
                Error.Validation(
                    ErrorCodes.ValidationError,
                    "يجب رفع صورة واحدة على الأقل للمنتج",
                    "At least one image must be uploaded for the item"
                )
                    },
                    "يجب رفع صورة واحدة على الأقل",
                    "At least one image is required"
                );
            }

            await _uow.GetRepository<Item, int>().AddAsync(item);
            await _uow.SaveChangesAsync();

            return await GetItemByIdAsync(item.Id);
        }

        public async Task<Result<bool>> DeleteItemAsync(int id, string requesterId)
        {
            var item = await _uow.GetRepository<Item, int>().GetByIdAsync(id);

            if (item is null)
                return Result<bool>.Failure(
                    new List<Error> { Error.NotFound(ErrorCodes.ItemNotFound, "المنتج غير موجود", "Item not found") },
                    "المنتج غير موجود",
                    "Item not found",
                    404
                );

            if (item.OwnerId != requesterId)
                return Result<bool>.Failure(
                    new List<Error> { Error.Unauthorized(ErrorCodes.ItemUnauthorized, "ليس لديك صلاحية حذف هذا المنتج", "You are not authorized to delete this item") },
                    "ليس لديك صلاحية",
                    "Unauthorized",
                    401
                );

            foreach (var image in item.Images)
                await _fileStorageService.DeleteImageAsync(image.PublicId);

            _uow.GetRepository<Item, int>().Delete(item);
            await _uow.SaveChangesAsync();

            return Result<bool>.Success(
                true,
                "تم حذف المنتج بنجاح",
                "Item deleted successfully"
            );
        }

        public async Task<Result<IEnumerable<CategoryResponseDTO>>> GetAllCategoriesAsync()
        {
            var categories = await _uow.GetRepository<Category, int>().GetAllAsync();
            var data = _mapper.Map<IEnumerable<CategoryResponseDTO>>(categories);

            return Result<IEnumerable<CategoryResponseDTO>>.Success(
                data,
                "تم احضار الفئات بنجاح",
                "Categories fetched successfully"
            );
        }

        public async Task<Result<PaginatedResult<ItemResponseDTO>>> GetAllItemsAsync(ItemQueryParams p , string? userId = null)
        {
            var spec = new ItemSpecifications(p);
            var countSpec = new ItemCountSpecification(p);    

            var repo = _uow.GetRepository<Item,int>();
            var items = await repo.GetAllAsync(spec);
            var count = await _uow.GetRepository<Item, int>().CountAsync(countSpec);
            var data = _mapper.Map<IEnumerable<ItemResponseDTO>>(items);

            if (!string.IsNullOrEmpty(userId))
            {
                var favRepo = _uow.GetRepository<FavoriteItem, int>();
                foreach (var dto in data)
                {
                    var favSpec = new FavoriteItemsSpecification(userId, dto.Id);
                    var fav = await favRepo.GetByIdAsync(favSpec);
                    dto.IsFavourite = fav is not null;
                }
            }

            return Result<PaginatedResult<ItemResponseDTO>>.Success(
            new PaginatedResult<ItemResponseDTO>(p.PageIndex, p.PageSize, count, data),
            "تم احضار المنتجات بنجاح",
            "Items fetched successfully"
            );
        }

        public async Task<Result<ItemResponseDTO>> GetItemByIdAsync(int id)
        {
            var spec = new ItemByIdSpecification(id);
            var item = await _uow.GetRepository<Item, int>().GetByIdAsync(spec);
            if (item is null)
                return Result<ItemResponseDTO>.Failure(
                    new List<Error> { Error.NotFound(ErrorCodes.ItemNotFound, "المنتج غير موجود", "Item not found") },
                    "المنتج غير موجود",
                    "Item not found",
                    404
                );

            return Result<ItemResponseDTO>.Success(
                 _mapper.Map<ItemResponseDTO>(item),
                "تم احضار المنتج بنجاح",
                "Item fetched successfully"
                );
        }

        public async Task<Result<PaginatedResult<ItemResponseDTO>>> GetMyListingsAsync(ItemQueryParams p, string ownerId)
        {
            p.OwnerId = ownerId;
            return await GetAllItemsAsync(p);
        }

        public async Task<Result<bool>> ToggleAvailabilityAsync(int id, string requesterId)
        {
            var item = await _uow.GetRepository<Item, int>().GetByIdAsync(id);

            if (item is null)
                return Result<bool>.Failure(
                    new List<Error> { Error.NotFound(ErrorCodes.ItemNotFound, "العنصر غير موجود", "Item not found") },
                    "العنصر غير موجود",
                    "Item not found",
                    404
                );

            if (item.OwnerId != requesterId)
                return Result<bool>.Failure(
                    new List<Error> { Error.Unauthorized(ErrorCodes.ItemUnauthorized, "ليس لديك صلاحية تعديل هذا العنصر", "You are not authorized to modify this item") },
                    "ليس لديك صلاحية",
                    "Unauthorized",
                    401
                );

            item.IsAvailable = !item.IsAvailable;

            _uow.GetRepository<Item, int>().Update(item);
            await _uow.SaveChangesAsync();

            return Result<bool>.Success(
                true,
                $"تم تغيير حالة العنصر إلى {(item.IsAvailable ? "متاح" : "غير متاح")}",
                $"Item is now {(item.IsAvailable ? "available" : "unavailable")}"
            );
        }

        public async Task<Result<ItemResponseDTO>> UpdateItemAsync(int id, UpdateItemDTO request, string requesterId)
        {
            var spec = new ItemByIdSpecification(id);
            var item = await _uow.GetRepository<Item, int>().GetByIdAsync(spec);

           
            if (item is null)
                return Result<ItemResponseDTO>.Failure(
                    new List<Error> { Error.NotFound(ErrorCodes.ItemNotFound, "المنتج غير موجود", "Item not found") },
                    "المنتج غير موجود",
                    "Item not found",
                    404
                );

            if (item.OwnerId != requesterId)
                return Result<ItemResponseDTO>.Failure(
                    new List<Error> { Error.Unauthorized(ErrorCodes.ItemUnauthorized, "ليس لديك صلاحية تعديل هذا المنتج", "You are not authorized to update this item") },
                    "ليس لديك صلاحية",
                    "Unauthorized",
                    401
                );

            // validate condition if sent

            if (request.Condition is not null)
            {
                // validate condition
                var mappedCondition = ArabicMapper.MapCondition(request.Condition);
                if (!Enum.TryParse<ItemCondition>(mappedCondition, out var condition))
                    return Result<ItemResponseDTO>.Failure(
                        new List<Error>
                        {
                Error.Validation(
                    ErrorCodes.ValidationError,
                    "حالة المنتج غير صحيحة ، يجب أن تكون : أول استخدام, جديد, مستخدم, أو مستخدم بشدة",
                    "Invalid item condition, must be: BrandNew, New, Used or HeavilyUsed"
                )
                        },
                        "حالة المنتج غير صحيحة",
                        "Invalid item condition"
                    );
                item.Condition = condition;
            }

            // validate rent unit if sent
            if (request.RentUnit is not null)
            {
                var mappedRentUnit = ArabicMapper.MapRentUnit(request.RentUnit);
                if (!Enum.TryParse<RentUnit>(mappedRentUnit, out var rentUnit))
                    return Result<ItemResponseDTO>.Failure(
                        new List<Error>
                        {
                Error.Validation(
                    ErrorCodes.ValidationError,
                    "نوع الإيجار غير صحيح يجب أن يكون: يومي, أسبوعي, أو شهري",
                    "Invalid rent unit, must be: Daily, Weekly or Monthly"
                )
                        },
                        "وحدة الإيجار غير صحيحة",
                        "Invalid rent unit"
                    );
                item.RentUnit = rentUnit.ToString();
            }

            // validate category by name if sent
            if (request.CategoryName is not null)
            {
                var mappedCategory = ArabicMapper.MapCategory(request.CategoryName);
                var categorySpec = new CategoryByNameSpecification(mappedCategory);
                var category = await _uow.GetRepository<Category, int>().GetByIdAsync(categorySpec);

                if (category is null)
                    return Result<ItemResponseDTO>.Failure(
                        new List<Error>
                        {
                Error.NotFound(
                    ErrorCodes.CategoryNotFound,
                    "الفئة غير موجودة",
                    "Category not found"
                )
                        },
                        "الفئة غير موجودة",
                        "Category not found",
                        404
                    );
                item.CategoryId = category.Id;
            }

            // apply simple fields
            if (request.Name is not null)
                item.Name = request.Name;
            if (request.Description is not null)
                item.Description = request.Description;
            if (request.Price.HasValue)              
                item.Price = request.Price.Value;
            if (request.Insurance.HasValue) 
                item.Insurance = request.Insurance.Value;

            // handle images if new ones were sent
            if (request.Images is not null && request.Images.Any())
            {
                // delete old images from Cloudinary
                foreach (var image in item.Images)
                {
                    var deleteResult = await _fileStorageService.DeleteImageAsync(image.PublicId);
                    if (!deleteResult.IsSuccess)
                        return Result<ItemResponseDTO>.Failure(
                            new List<Error> { Error.Failure("حدث خطأ أثناء حذف الصورة القديمة", "Failed to delete old image") },
                            "حدث خطأ أثناء حذف الصورة",
                            "Failed to delete old image",
                            500
                        );
                }

                // clear old images from DB
                item.Images.Clear();

                // upload and add new images
                foreach (var image in request.Images)
                {
                    var uploadResult = await _fileStorageService.UploadImageAsync(image, "items");
                    if (!uploadResult.IsSuccess)
                        return Result<ItemResponseDTO>.Failure(
                            new List<Error> { Error.Failure("حدث خطأ أثناء رفع الصورة", "Image upload failed") },
                            "حدث خطأ أثناء رفع الصورة",
                            "Image upload failed",
                            500
                        );

                    item.Images.Add(new ItemImages
                    {
                        Url = uploadResult.Data!.Url!,
                        PublicId = uploadResult.Data!.PublicId!
                    });
                }
            }

            _uow.GetRepository<Item, int>().Update(item);
            await _uow.SaveChangesAsync();

            return await GetItemByIdAsync(item.Id);
        }


        #region Average Rate Update
        public async Task UpdateAverageRateAsync(int itemId)
        {
            var spec = new ReviewSpecification(itemId, 1, int.MaxValue);
            var reviews = await _uow.GetRepository<Review, int>()
                              .GetAllAsync(spec);

            var item = await _uow.GetRepository<Item, int>()
                           .GetByIdAsync(itemId);
            if (item is null) return;

            item.AverageRate = reviews.Any()
                ? reviews.Average(r => r.Rate)
                : 0;

            _uow.GetRepository<Item, int>().Update(item);
            await _uow.SaveChangesAsync();
        }
        #endregion
    }
}
