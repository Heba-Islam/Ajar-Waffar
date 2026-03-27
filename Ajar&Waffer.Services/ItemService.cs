using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.ItemModule.Enums;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Services.SpecificationServices.ItemSpecification;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.ItemDTOs;
using AutoMapper;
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

        public ItemService(IMapper mapper , IUnitOfWork unitOfWork , IFileStorageService fileStorageService )
        {
            _mapper = mapper;
            _uow = unitOfWork;
            _fileStorageService = fileStorageService;
        }
        public async Task<Result<ItemResponseDTO>> AddItemAsync(AddItemDTO request, string ownerId)
        {
            // validate condition
            if (!Enum.TryParse<ItemCondition>(request.Condition, out var condition))
                return Result<ItemResponseDTO>.Failure(
                    new List<Error>
                    {
                Error.Validation(
                    ErrorCodes.ValidationError,
                    "حالة المنتج غير صحيحة ، يجب أن تكون : أول استخدام, جديد, استخدام خفيف, أو مستخدم",
                    "Invalid item condition, must be: Brand New, New, Used, HeavilyUsed"
                )
                    },
                    "حالة المنتج غير صحيحة",
                    "Invalid item condition"
                );

            // validate rent unit
            if (!Enum.TryParse<RentUnit>(request.RentUnit, out var rentUnit))
                return Result<ItemResponseDTO>.Failure(
                    new List<Error>
                    {
                Error.Validation(
                    ErrorCodes.ValidationError,
                    "نوع الإيجار غير صحيح يجب أن يكون: يومي, أسبوعي, أو شهري",
                    "Invalid rent unit, must be: daily, weekly, monthly"
                )
                    },
                    "وحدة الإيجار غير صحيحة",
                    "Invalid rent unit"
                );

            // validate category by name
            var categorySpec = new CategoryByNameSpecification(request.CategoryName);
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
                            null,
                            "فشل رفع الصورة",
                            "Image upload failed"
                        );

                    item.Images.Add(new ItemImages
                    {
                        Url = uploadResult.Data!.Url,
                        PublicId = uploadResult.Data!.PublicId
                    });
                }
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

        public async Task<Result<PaginatedResult<ItemResponseDTO>>> GetAllItemsAsync(ItemQueryParams p)
        {
            var spec = new ItemSpecifications(p);
            var countSpec = new ItemCountSpecification(p);    

            var repo = _uow.GetRepository<Item,int>();
            var items = await repo.GetAllAsync(spec);
            var count = await _uow.GetRepository<Item, int>().CountAsync(countSpec);
            var data = _mapper.Map<IEnumerable<ItemResponseDTO>>(items);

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
                if (!Enum.TryParse<ItemCondition>(request.Condition, out var condition))
                    return Result<ItemResponseDTO>.Failure(
                        new List<Error> { Error.Validation(ErrorCodes.ValidationError, "حالة المنتج غير صالحة", "Invalid item condition") },
                        "حالة المنتج غير صالحة",
                        "Invalid item condition",
                        400
                    );
                item.Condition = condition;
            }

            // validate rent unit if sent
            if (request.RentUnit is not null)
            {
                if (!Enum.TryParse<RentUnit>(request.RentUnit, out var rentUnit))
                    return Result<ItemResponseDTO>.Failure(
                        new List<Error> { Error.Validation(ErrorCodes.ValidationError, "وحدة الإيجار غير صالحة", "Invalid rent unit") },
                        "وحدة الإيجار غير صالحة",
                        "Invalid rent unit",
                        400
                    );
                item.RentUnit = rentUnit.ToString();
            }

            // validate category by name if sent
            if (request.CategoryName is not null) 
            {
                var categorySpec = new CategoryByNameSpecification(request.CategoryName);
                var category = await _uow.GetRepository<Category, int>().GetByIdAsync(categorySpec);

                if (category is null)
                    return Result<ItemResponseDTO>.Failure(
                        new List<Error> { Error.NotFound(ErrorCodes.CategoryNotFound, "الفئة غير موجودة", "Category not found") },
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
                item.Price = request.Price;
                item.Insurance = request.Insurance;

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
                        Url = uploadResult.Data!.Url,
                        PublicId = uploadResult.Data!.PublicId
                    });
                }
            }

            _uow.GetRepository<Item, int>().Update(item);
            await _uow.SaveChangesAsync();

            return await GetItemByIdAsync(item.Id);
        }
    }
}
