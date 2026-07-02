using Ajar_Waffer.Domain.Entities.FavoriteItemModule;
using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.ItemModule.Enums;
using Ajar_Waffer.Domain.Entities.ReviewModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Ajar_Waffer.Services.AIServices;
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
        private readonly IGeminiClient _geminiClient;

        public ItemService(IMapper mapper , IUnitOfWork unitOfWork , IFileStorageService fileStorageService , Ajar_WafferDbContext context, IGeminiClient geminiClient)
        {
            _mapper = mapper;
            _uow = unitOfWork;
            _fileStorageService = fileStorageService;
            _context = context;
            _geminiClient = geminiClient;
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

        #region Ai Price suggesstion
        public async Task<Result<PriceSuggestionResponseDTO>> SuggestPriceAsync(SuggestPriceRequestDTO request)
        {
            var mappedCondition = ArabicMapper.MapCondition(request.Condition);
            var mappedRentUnit = ArabicMapper.MapRentUnit(request.RentUnit);
            var mappedCategory = ArabicMapper.MapCategory(request.CategoryName);

            if (!Enum.TryParse<ItemCondition>(mappedCondition, out var condition) ||
                !Enum.TryParse<RentUnit>(mappedRentUnit, out var rentUnit))
            {
                return Result<PriceSuggestionResponseDTO>.Failure(
                 new List<Error> { Error.Validation(ErrorCodes.ValidationError, "بيانات غير صحيحة", "Invalid condition or rent unit") },
                 "بيانات غير صحيحة", "Invalid input");
            }

            var categorySpec = new CategoryByNameSpecification(mappedCategory);
            var category = await _uow.GetRepository<Category, int>().GetByIdAsync(categorySpec);
            if (category is null){
                return Result<PriceSuggestionResponseDTO>.Failure(
                    new List<Error> { Error.NotFound(ErrorCodes.CategoryNotFound, "الفئة غير موجودة", "Category not found") },
                    "الفئة غير موجودة", "Category not found", 404);
            }

            var repo = _uow.GetRepository<Item, int>();

            var strictSpec = new ComparableItemsSpecification(category.Id, condition);
            var strictMatches = await repo.GetAllAsync(strictSpec);
            var dailyPrices = strictMatches.Select(i => PriceNormalizationHelper.ToDailyPrice(i.Price, Enum.Parse<RentUnit>(i.RentUnit))).ToList();
            bool conditionMatched = true;

            if (dailyPrices.Count < 3)
            {
                var widenedSpec = new ComparableItemsSpecification(category.Id);
                var widenedMatches = await repo.GetAllAsync(widenedSpec);
                dailyPrices = widenedMatches.Select(i => PriceNormalizationHelper.ToDailyPrice(i.Price, Enum.Parse<RentUnit>(i.RentUnit))).ToList();
                conditionMatched = false;
            }
            if (dailyPrices.Count == 0)
            {
                return Result<PriceSuggestionResponseDTO>.Success(
                    new PriceSuggestionResponseDTO
                    {
                        SuggestedPrice = null,
                        IsAiEnhanced = false,
                        ConditionMatched = false,
                        SampleSize = 0,
                        MessageAr = "لا توجد بيانات كافية في هذه الفئة بعد، حدد سعرك الخاص",
                        MessageEn = "Not enough listings yet in this category — set your own price"
                    },
                    "لا توجد بيانات كافية", "Insufficient data");
            }
            var min = dailyPrices.Min();
            var max = dailyPrices.Max();
            var avg = dailyPrices.Average();

            decimal? suggestedDaily = avg;
            bool isAiEnhanced = false;

            if (dailyPrices.Count >= 3)
            {
                var prompt = BuildGeminiPrompt(mappedCategory, mappedCondition, conditionMatched, min, max, avg, dailyPrices.Count);
                var aiResponse = await _geminiClient.GenerateAsync(prompt);
                Console.WriteLine($"[DEBUG] SampleSize={dailyPrices.Count}, RawGeminiResponse='{aiResponse}'");
                if (decimal.TryParse(aiResponse?.Trim(), out var aiSuggested))
                {
                    suggestedDaily = aiSuggested;
                    isAiEnhanced = true;
                }
            }
            var finalSuggested = PriceNormalizationHelper.FromDailyPrice(suggestedDaily!.Value, rentUnit);

            return Result<PriceSuggestionResponseDTO>.Success(
                new PriceSuggestionResponseDTO
                {
                    SuggestedPrice = Math.Round(finalSuggested, 2),
                    MinPrice = Math.Round(PriceNormalizationHelper.FromDailyPrice(min, rentUnit), 2),
                    MaxPrice = Math.Round(PriceNormalizationHelper.FromDailyPrice(max, rentUnit), 2),
                    AveragePrice = Math.Round(PriceNormalizationHelper.FromDailyPrice(avg, rentUnit), 2),
                    IsAiEnhanced = isAiEnhanced,
                    ConditionMatched = conditionMatched,
                    SampleSize = dailyPrices.Count,
                    MessageAr = isAiEnhanced ? "تم اقتراح السعر بناءً على الذكاء الاصطناعي" : "تم اقتراح السعر بناءً على البيانات المتاحة",
                    MessageEn = isAiEnhanced ? "AI-enhanced price suggestion" : "Statistics-based price suggestion"
                },
                "تم اقتراح السعر بنجاح", "Price suggested successfully");
        }

        private string BuildGeminiPrompt(string category, string condition, bool conditionMatched, decimal min, decimal max, decimal avg, int sampleSize)
        {
            return $@"You are helping suggest a fair daily rental price in EGP for a peer-to-peer rental marketplace in Egypt.Category: {category}
            Item condition: {condition}
            {(conditionMatched ? "" : "Note: comparable items below span multiple conditions, not just this one.")}
            Existing comparable rental prices (per day, EGP), based on {sampleSize} similar listings:
            Min: {min:F2}, Max: {max:F2}, Average: {avg:F2}
            Suggest a single fair daily price for this item, adjusting for its condition relative to the comparables.
            Respond with ONLY a number (e.g. 45.00), no currency symbol, no explanation, no extra text.";
        }
        #endregion
    }
}
