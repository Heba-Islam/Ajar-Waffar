using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.ReviewModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Services.SpecificationServices.ReviewSpecifications;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.ReviewDTOs;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IItemService _itemService;
        private readonly IAuthenticationService _authenticationService;

        public ReviewService(IUnitOfWork unitOfWork, IMapper mapper,
            IItemService itemService, IAuthenticationService authenticationService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _itemService = itemService;
            _authenticationService = authenticationService;
        }
        public async Task<Result<ReviewResponseDTO>> AddReviewAsync(string currentUserId, AddReviewRequestDTO dto)
        {
            return dto.ReviewType switch
            {
                ReviewType.RenterToItem => await AddRenterToItemReviewAsync(currentUserId, dto),
                ReviewType.RenterToOwner => await AddUserReviewAsync(currentUserId, dto),
                ReviewType.OwnerToRenter => await AddUserReviewAsync(currentUserId, dto),
                _ => Result<ReviewResponseDTO>.Failure(
                        [Error.Validation(ErrorCodes.InvalidReviewType, "نوع تقييم غير صحيح", "Invalid review type")],
                        "بيانات غير صحيحة", "Validation error", 400)
            };
        }
        public async Task<Result<IReadOnlyList<ReviewResponseDTO>>> GetItemReviewsAsync(int itemId, int pageIndex = 1, int pageSize = 10)
        {
            var spec = new ReviewSpecification(itemId, pageIndex, pageSize);
            var reviews = await _unitOfWork.GetRepository<Review, int>()
                .GetAllAsync(spec);

            return Result<IReadOnlyList<ReviewResponseDTO>>.Success(
                _mapper.Map<IReadOnlyList<ReviewResponseDTO>>(reviews),
                "تم الجلب بنجاح", "Fetched successfully");
        }
        public async Task<Result<IReadOnlyList<ReviewResponseDTO>>> GetUserReviewsAsync(string userId, int pageIndex = 1, int pageSize = 10)
        {
            var spec = new ReviewSpecification(userId, pageIndex, pageSize);
            var reviews = await _unitOfWork.GetRepository<Review, int>()
                              .GetAllAsync(spec);

            return Result<IReadOnlyList<ReviewResponseDTO>>.Success(
                _mapper.Map<IReadOnlyList<ReviewResponseDTO>>(reviews),
                "تم الجلب بنجاح", "Fetched successfully");
        }
        public async Task<Result<IReadOnlyList<ReviewResponseDTO>>> GetReviewsAboutUserAsync(string userId, int pageIndex = 1, int pageSize = 10)
        {
            var spec = ReviewSpecification.ForReviewedUser(userId, pageIndex, pageSize);
            var reviews = await _unitOfWork.GetRepository<Review, int>()
                              .GetAllAsync(spec);

            return Result<IReadOnlyList<ReviewResponseDTO>>.Success(
                _mapper.Map<IReadOnlyList<ReviewResponseDTO>>(reviews),
                "تم الجلب بنجاح", "Fetched successfully");
        }

        public async Task<Result<bool>> DeleteReviewAsync(string currentUserId, int reviewId)
        {
            var reviewRepo = _unitOfWork.GetRepository<Review, int>();

            var spec = new ReviewSpecification(reviewId);
            var review = await reviewRepo.GetByIdAsync(spec);

            if (review is null)
                return Result<bool>.Failure(
                    [Error.NotFound(ErrorCodes.ReviewNotFound, "التقييم غير موجود", "Review not found")],
                    "غير موجود", "Not found", 404);

            if (review.AuthorId != currentUserId)
                return Result<bool>.Failure(
                    [Error.Forbidden(ErrorCodes.ReviewUnauthorized, "غير مصرح لك", "Unauthorized")],
                    "غير مصرح", "Forbidden", 403);

            reviewRepo.Delete(review);

            if (review.ReviewType == (int)ReviewType.RenterToItem)
                await _itemService.UpdateAverageRateAsync(review.ItemId);
            if (review.ReviewType == (int)ReviewType.RenterToOwner ||
                review.ReviewType == (int)ReviewType.OwnerToRenter)
            {
                await _authenticationService.UpdateUserAverageRateAsync(review.ReviewedUserId!);
            }

            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true, "تم الحذف", "Deleted");
        }

        private async Task<Result<ReviewResponseDTO>> AddRenterToItemReviewAsync(string currentUserId, AddReviewRequestDTO dto)
        {
            var itemRepo = _unitOfWork.GetRepository<Item, int>();
            var reviewRepo = _unitOfWork.GetRepository<Review, int>();

            // 1. Item exists?
            var item = await itemRepo.GetByIdAsync(dto.ItemId);
            if (item is null)
                return Result<ReviewResponseDTO>.Failure(
                    [Error.NotFound(ErrorCodes.ItemNotFound, "العنصر غير موجود", "Item not found")],
                    "غير موجود", "Not found", 404);

            // 2. المستأجر مش المالك
            if (item.OwnerId == currentUserId)
                return Result<ReviewResponseDTO>.Failure(
                    [Error.Forbidden(ErrorCodes.ReviewUnauthorized, "لا يمكنك تقييم عنصرك", "Cannot review your own item")],
                    "غير مسموح", "Forbidden", 403);



            // 3. مش عامل review قبل كده على نفس الـ item
            var dupSpec = new ReviewSpecification(currentUserId, dto.ItemId, dto.ReviewType);
            var existing = await reviewRepo.GetByIdAsync(dupSpec);
            if (existing is not null)
                return Result<ReviewResponseDTO>.Failure(
                    [Error.Validation(ErrorCodes.ReviewAlreadyExists, "سبق وأضفت تقييماً لهذا العنصر", "Review already exists")],
                    "موجود بالفعل", "Conflict", 409);

            // 4. Create
            var review = new Review
            {
                ReviewText = dto.ReviewText,
                Rate = dto.Rate,
                CreateAt = DateTime.UtcNow,
                ItemId = dto.ItemId,
                AuthorId = currentUserId,
                ReviewType = (int)dto.ReviewType,
                ReviewedUserId = null  // مش محتاجها هنا
            };

            await reviewRepo.AddAsync(review);
            await _unitOfWork.SaveChangesAsync();
            await _itemService.UpdateAverageRateAsync(dto.ItemId);
            

            var saved = await reviewRepo.GetByIdAsync(new ReviewSpecification(review.Id));
            return Result<ReviewResponseDTO>.Success(
                _mapper.Map<ReviewResponseDTO>(saved),
                "تم إضافة التقييم", "Review added", 201);
        }
        private async Task<Result<ReviewResponseDTO>> AddUserReviewAsync(string currentUserId, AddReviewRequestDTO dto)
        {
            var reviewRepo = _unitOfWork.GetRepository<Review, int>();

            // 1. ReviewedUserId مطلوب
            if (string.IsNullOrEmpty(dto.ReviewedUserId))
                return Result<ReviewResponseDTO>.Failure(
                    [Error.Validation(ErrorCodes.InvalidReviewType, "مطلوب معرف المستخدم", "ReviewedUserId is required")],
                    "بيانات غير صحيحة", "Validation error", 400);

            // 2. مش بيقيم نفسه
            if (dto.ReviewedUserId == currentUserId)
                return Result<ReviewResponseDTO>.Failure(
                    [Error.Forbidden(ErrorCodes.ReviewUnauthorized, "لا يمكنك تقييم نفسك", "Cannot review yourself")],
                    "غير مسموح", "Forbidden", 403);


            // 3. مش عامل review قبل كده على نفس الشخص بنفس النوع
            var dupSpec = new ReviewUserSpecification(currentUserId, dto.ReviewedUserId, dto.ReviewType);
            var existing = await reviewRepo.GetByIdAsync(dupSpec);
            if (existing is not null)
                return Result<ReviewResponseDTO>.Failure(
                    [Error.Validation(ErrorCodes.ReviewAlreadyExists, "سبق وأضفت تقييماً لهذا المستخدم", "Review already exists")],
                    "موجود بالفعل", "Conflict", 409);

            // 4. Create
            var review = new Review
            {
                ReviewText = dto.ReviewText,
                Rate = dto.Rate,
                CreateAt = DateTime.UtcNow,
                ItemId = dto.ItemId,
                AuthorId = currentUserId,
                ReviewType = (int)dto.ReviewType,
                ReviewedUserId = dto.ReviewedUserId
            };

            await reviewRepo.AddAsync(review);
            await _unitOfWork.SaveChangesAsync();
            await _authenticationService.UpdateUserAverageRateAsync(dto.ReviewedUserId);
            

            var saved = await reviewRepo.GetByIdAsync(new ReviewSpecification(review.Id));
            return Result<ReviewResponseDTO>.Success(
                _mapper.Map<ReviewResponseDTO>(saved),
                "تم إضافة التقييم", "Review added", 201);
        }

    }
}
