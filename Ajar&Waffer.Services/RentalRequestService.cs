using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Ajar_Waffer.Services.SpecificationServices.ItemSpecification;
using Ajar_Waffer.Services.SpecificationServices.RequestSpecification;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.RentalRequestDTOs;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class RentalRequestService : IRentalRequestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;
        private readonly Ajar_WafferDbContext _context;

        public RentalRequestService(IUnitOfWork unitOfWork, IMapper mapper, INotificationService notificationService, Ajar_WafferDbContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _notificationService = notificationService;
            _context = context;
        }
        public async Task<Result<bool>> AcceptRequestAsync(int id, string ownerId)
        {
            var spec = new RequestByIdSpecification(id);
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var request = await repo.GetByIdAsync(spec);

            if (request is null) {
                return Result<bool>.Failure(
                new List<Error> { Error.NotFound(ErrorCodes.RentalRequestNotFound,
                    "الطلب غير موجود", "Request not found") },
                "الطلب غير موجود", "Request not found", 404
                );
            }

            if (request.Item.Owner.Id != ownerId) {
                return Result<bool>.Failure(
                    new List<Error> { Error.Unauthorized(ErrorCodes.ItemUnauthorized,
                    "ليس لديك صلاحية قبول هذا الطلب",
                    "You are not authorized to accept this request") },
                "ليس لديك صلاحية", "Unauthorized", 401
                    );
            }

            if (request.rentalRequestStatus != RequestStatus.Pending) {
                return Result<bool>.Failure(
                new List<Error> { Error.Validation(ErrorCodes.ValidationError,
                    "لا يمكنك قبول طلب إلا إذا كانت حالته قيد الموافقة ",
                    "Only pending requests can be accepted") },
                "حالة الطلب غير صالحة", "Invalid request status"
            );
            }

            if (DateTime.UtcNow > request.StartDate.ToDateTime(TimeOnly.MinValue))
            {
                return Result<bool>.Failure(
                new List<Error> { Error.Validation(ErrorCodes.ValidationError,
                    "لا يمكنك قبول طلب يبدأ في تاريخ سابق",
                    "Start date cannot be in the past") },
                "تاريخ البدء غير صالح", "Invalid start date"
            );
            }

            request.rentalRequestStatus = RequestStatus.Approved;

            if (DateTime.UtcNow == request.StartDate.ToDateTime(TimeOnly.MinValue))
            {
                request.Item.IsAvailable = false;
            }

            repo.Update(request);
            await _unitOfWork.SaveChangesAsync();

            await _notificationService.SendToUserAsync(
            request.RenteeId,
            $"تم قبول طلبك للإيجار",
            $"تم قبول طلب استئجارك للعنصر '{request.Item.Name}'!",
            new Dictionary<string, string>
            {
                { "type", "REQUEST_ACCEPTED" },
                { "requestId", id.ToString() },
                { "itemId", request.Item.Id.ToString() },
                { "titleAr", "تم قبول طلبك للإيجار" },
                { "titleEn", "Rental request approved" },
                { "bodyAr", $"تم قبول طلبك لإيجار الوحدة{request.Item.Name}" },
                { "bodyEn", $"your rental request to rent {request.Item.Name} has been approved!" }
            }
            );

            return Result<bool>.Success(true, "تم قبول الطلب بنجاح", "Request accepted successfully");

        }

        public async Task<Result<bool>> CancelRequestAsync(int id, string renteeId)
        {
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var request = await repo.GetByIdAsync(id);

            if (request is null)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.NotFound(ErrorCodes.RentalRequestNotFound,
                    "الطلب غير موجود", "Request not found") },
                    "الطلب غير موجود", "Request not found", 404
                );
            }

            if (request.RenteeId != renteeId)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.Unauthorized(ErrorCodes.RentalRequestUnauthorized,
                    "ليس لديك صلاحية إلغاء هذا الطلب",
                    "You are not authorized to cancel this request") },
                    "ليس لديك صلاحية", "Unauthorized", 401
                );
            }

            if (request.rentalRequestStatus != RequestStatus.Pending)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.Validation(ErrorCodes.ValidationError,
                    "لا يمكن إلغاء طلب إلا إذا كان قيد الموافقة",
                    "Only pending requests can be cancelled") },
                    "حالة الطلب غير صالحة", "Invalid request status"
                );
            }

            request.rentalRequestStatus = RequestStatus.Cancelled;
            repo.Delete(request);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true, "تم إلغاء الطلب بنجاح", "Request cancelled successfully");

        }

        public async Task<Result<bool>> CompleteRequestAsync(int id)
        {
            var spec = new RequestByIdSpecification(id);
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var request = await repo.GetByIdAsync(spec);

            if (request is null)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.NotFound(ErrorCodes.RentalRequestNotFound,
                    "الطلب غير موجود", "Request not found") },
                    "الطلب غير موجود", "Request not found", 404
                );
            }

            if (request.rentalRequestStatus != RequestStatus.Approved)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.Validation(ErrorCodes.ValidationError,
                    "لا يمكن إكمال طلب غير مقبول",
                    "Only accepted requests can be completed") },
                    "حالة الطلب غير صالحة", "Invalid request status"
                );
            }

            request.rentalRequestStatus = RequestStatus.Completed;
            request.Item.IsAvailable = true;

            repo.Update(request);
            await _unitOfWork.SaveChangesAsync();

            await _notificationService.SendToUserAsync(
            request.RenteeId,
            "انتهت فترة الإيجار",
            $"انتهت فترة استئجارك للعنصر '{request.Item.Name}'. نتمنى أن تكون تجربتك ممتازة!",
            new Dictionary<string, string>
            {
                { "type", "RENTAL_COMPLETED" },
                { "requestId", id.ToString() },
                { "itemId", request.Item.Id.ToString() },
                { "titleAr", "انتهت فترة الإيجار" },
                { "titleEn", "Rental period ended" },
                { "bodyAr", $"انتهت فترة استئجارك للعنصر '{request.Item.Name}'. نتمنى أن تكون تجربتك ممتازة!" },
                { "bodyEn", $"Your rental period for '{request.Item.Name}' has ended. We hope you had a great experience!" }
            });

            await _notificationService.SendToUserAsync(
            request.Item.OwnerId,
            "انتهت فترة الإيجار",
            $"انتهت فترة استئجار عنصرك '{request.Item.Name}'. يمكنك الآن إعادة عرضه للإيجار!",
            new Dictionary<string, string>
            {
                { "type", "RENTAL_COMPLETED" },
                { "requestId", id.ToString() },
                { "itemId", request.Item.Id.ToString() },
                { "titleAr", "انتهت فترة الإيجار" },
                { "titleEn", "Rental period ended" },
                { "bodyAr", $"انتهت فترة استئجار عنصرك '{request.Item.Name}'.يمكنك الآن إعادة عرضه للإيجار  !" },
                { "bodyEn", $"The rental period for your item '{request.Item.Name}' has ended. You can now list it again!" }
            });

            return Result<bool>.Success(true, "تم إكمال الطلب بنجاح", "Request completed successfully");

        }

        public async Task<Result<bool>> DeclineRequestAsync(int id, string ownerId)
        {
            var spec = new RequestByIdSpecification(id);
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var request = await repo.GetByIdAsync(spec);

            if (request is null)
            {
                return Result<bool>.Failure(
                new List<Error> { Error.NotFound(ErrorCodes.RentalRequestNotFound,
                    "الطلب غير موجود", "Request not found") },
                "الطلب غير موجود", "Request not found", 404
            ); }
            if (request.Item.Owner.Id != ownerId)
            {
                return Result<bool>.Failure(
                    new List<Error> { Error.Unauthorized(ErrorCodes.RentalRequestUnauthorized,
                    "ليس لديك صلاحية رفض هذا الطلب",
                    "You are not authorized to decline this request") },
                "ليس لديك صلاحية", "Unauthorized", 401
                    ); }
            if (request.rentalRequestStatus != RequestStatus.Pending)
            {
                return Result<bool>.Failure(
                new List<Error> { Error.Validation(ErrorCodes.ValidationError,
                    "لا يمكنك رفض طلب إلا إذا كانت حالته قيد الموافقة ",
                    "Only pending requests can be declined") },
                "حالة الطلب غير صالحة", "Invalid request status"
            );
            }

            await _notificationService.SendToUserAsync(
            request.RenteeId,
            "تم رفض طلبك",
            $"تم رفض طلب استئجارك للعنصر '{request.Item.Name}'.",
            new Dictionary<string, string>
            {
                { "type", "REQUEST_DECLINED" },
                { "requestId", id.ToString() },
                { "itemId", request.Item.Id.ToString() },
                { "titleAr", "تم رفض طلبك" },
                { "titleEn", "Rental request declined" },
                { "bodyAr", $"تم رفض طلب استئجارك للعنصر '{request.Item.Name}'." },
                { "bodyEn", $"Your rental request for '{request.Item.Name}' has been declined." }
            });

            request.rentalRequestStatus = RequestStatus.Rejected;
            repo.Delete(request);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true, "تم رفض الطلب وحذفه", "Request declined and deleted");
        }

        public async Task<Result<int>> GetNumberOfRentalsbyOwnerId(string OwnerId)
        {
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var spec = new OwnerCompletedRentalsCountSpecification(OwnerId);
            var count = await repo.CountAsync(spec);
            return Result<int>
                .Success(count,
                "تم جلب عدد الإيجارات بنجاح",
                "Rentals count fetched successfully");
        }

        public async Task<Result<int>> GetNumberOfRentalsbyRenteeId(string RenteeId)
        {
            var repo =  _unitOfWork.GetRepository<RentalRequest, int>();
            var spec = new RenteeCompletedRentalsCountSpecification(RenteeId);
            var count = await repo.CountAsync(spec);
            return Result<int>
                .Success(count,
                "تم جلب عدد الإيجارات بنجاح",
                "Rentals count fetched successfully");
        }

        public async Task<Result<PaginatedResult<OwnerRequestSummaryDTO>>> GetReceivedRequestsAsync(string ownerId, int pageIndex, int pageSize, RequestStatus? status)
        {
            var spec = new RequestsReceivedSpecification(ownerId, pageIndex, pageSize, status);
            var countSpec = new RequestsReceivedCountSpecification(ownerId, status);
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var requests = await repo.GetAllAsync(spec);
            var count = await repo.CountAsync(countSpec);
            var data = _mapper.Map<IEnumerable<OwnerRequestSummaryDTO>>(requests);

            return Result<PaginatedResult<OwnerRequestSummaryDTO>>.Success(
                new PaginatedResult<OwnerRequestSummaryDTO>(pageIndex, pageSize, count, data),
                "تم جلب الطلبات بنجاح",
                "Requests fetched successfully"
            );
        }

        public async Task<Result<RentalRequestDetailsDTO>> GetRequestByIdAsync(int id, string requesterId)
        {
            var spec = new RequestByIdSpecification(id);
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var request = await repo.GetByIdAsync(spec);

            if (request is null)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                    new List<Error> { Error.NotFound(ErrorCodes.RentalRequestNotFound,
                    "الطلب غير موجود", "Request not found") },
                    "الطلب غير موجود", "Request not found", 404
                );
            }
            if (request.RenteeId != requesterId && request.Item.OwnerId != requesterId)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                    new List<Error> { Error.Unauthorized(ErrorCodes.RentalRequestUnauthorized,
                    "ليس لديك صلاحية عرض هذا الطلب",
                    "You are not authorized to view this request") },
                    "ليس لديك صلاحية", "Unauthorized", 401
                );
            }

            return Result<RentalRequestDetailsDTO>.Success(
            _mapper.Map<RentalRequestDetailsDTO>(request),
            "تم جلب الطلب بنجاح",
            "Request fetched successfully"
        );
        }

        public async Task<Result<PaginatedResult<RentalRequestSummaryDTO>>> GetSentRequestsAsync(string renteeId, int pageIndex, int pageSize, RequestStatus? status = null)
        {
            var spec = new RequestsSentSpecification(renteeId, pageIndex, pageSize, status);
            var countSpec = new RequestsSentCountSpecification(renteeId, status);

            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var requests = await repo.GetAllAsync(spec);
            var count = await repo.CountAsync(countSpec);
            var data = _mapper.Map<IEnumerable<RentalRequestSummaryDTO>>(requests);

            return Result<PaginatedResult<RentalRequestSummaryDTO>>.Success(
                 new PaginatedResult<RentalRequestSummaryDTO>(pageIndex, pageSize, count, data),
                 "تم احضار الطلبات بنجاح",
                 "Requests fetched successfully");
        }

        public async Task<Result<RentalRequestDetailsDTO>> SendRequestAsync(CreateARequestDTO request, string renteeId)
        {
            if (request.AgreeToTerms == false)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                    new List<Error> { Error.Validation(ErrorCodes.DidNotAgreeToRentalTerms,
                    "يجب الموافقة على شروط الإيجار لإرسال الطلب",
                    "You must agree to the rental terms to send the request") },
                    "يجب الموافقة على الشروط", "Terms not agreed", 400);
            }
            if (request.FromDate >= request.ToDate)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                    new List<Error> { Error.Validation(ErrorCodes.ValidationError,
                "تاريخ البداية يجب أن يكون قبل تاريخ النهاية",
                "FromDate must be before ToDate") },
                    "تواريخ غير صالحة", "Invalid dates"
                );
            }
            if(request.FromDate.ToDateTime(TimeOnly.MinValue) < DateTime.UtcNow)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                    new List<Error> { Error.Validation(ErrorCodes.ValidationError,
                "تاريخ البداية لا يمكن أن يكون في الماضي",
                "FromDate cannot be in the past") },
                    "تاريخ غير صالح", "Invalid date"
                );
            }

            var itemSpec = new ItemByIdSpecification(request.ItemId);
            var itemRepo = _unitOfWork.GetRepository<Item, int>();
            var item = await itemRepo.GetByIdAsync(itemSpec);

            if (item is null) {
                return Result<RentalRequestDetailsDTO>.Failure(
                    new List<Error> { Error.NotFound(ErrorCodes.ItemNotFound,
                    "العنصر غير موجود", "Item not found") },
                    "العنصر غير موجود", "Item not found", 404
                );
            }
            if (item.OwnerId == renteeId)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                    new List<Error> { Error.Validation(ErrorCodes.ValidationError,
                   "لا يمكنك استئجار عنصرك الخاص",
                   "You cannot rent your own item") },
                    "عملية غير مسموح بها", "Operation not allowed"
                );
            }
            if (item.IsAvailable == false)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                    new List<Error> { Error.Validation(ErrorCodes.ValidationError,
                   "هذا العنصر غير متاح حالياً",
                   "This item is not available") },
                   "العنصر غير متاح", "Item not available"
                );
            }

            var rentee = await _context.Users.Include(u => u.Address).FirstOrDefaultAsync(u => u.Id == renteeId);

            #region rentee details validation
            if (rentee is null)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                    new List<Error> { Error.NotFound(ErrorCodes.UserNotFound,
                "المستخدم غير موجود", "User not found") },
                    "المستخدم غير موجود", "User not found", 404
                );
            }

            if (rentee.Address is null)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                    new List<Error> { Error.Validation(ErrorCodes.IncompleteAddress,
                "عنوان المستأجر غير كامل", "Adress Incomplete ") },
                    "عنوان المستأجر غير كامل", "Address Incomplete"
                );
            }

            if (rentee.Address.Governorate is null)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                   new List<Error> { Error.Validation(ErrorCodes.IncompleteAddress,
                "عنوان المستأجر ينقصه المحافظة", "Adress is missing governorate") },
                   "عنوان المستأجر ينقصه المحافظة", "Address  is missing governorate"
               );
            }

            if (rentee.Address.City is null)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                   new List<Error> { Error.Validation(ErrorCodes.IncompleteAddress,
                "عنوان المستأجر ينقصه المدينة", "Adress is missing city") },
                   "عنوان المستأجر ينقصه المدينة", "Address  is missing city"
               );
            }

            if (rentee.Address.Street is null)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                   new List<Error> { Error.Validation(ErrorCodes.IncompleteAddress,
                "عنوان المستأجر ينقصه الشارع", "Adress is missing street") },
                   "عنوان المستأجر ينقصه الشارع", "Address  is missing street"
               );
            }

            if (rentee.PhoneNumber is null)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                   new List<Error> { Error.Validation(ErrorCodes.IncompleteUserDetails,
                "رقم هاتف المستأجر غير موجود", "Rentee phone number is missing") },
                   "رقم هاتف المستأجر غير موجود", "Rentee phone number is missing"
               );
            }

            if (rentee.Email is null)
            {
                return Result<RentalRequestDetailsDTO>.Failure(
                   new List<Error> { Error.Validation(ErrorCodes.IncompleteUserDetails,
                "البريد الإلكتروني للمستأجر غير موجود", "Rentee email is missing") },
                   "البريد الإلكتروني للمستأجر غير موجود", "Rentee email is missing"
               );
            } 
            #endregion

            _context.Users.Update(rentee);
            await _context.SaveChangesAsync();

            var days = request.ToDate.DayNumber - request.FromDate.DayNumber;
            var totalPrice = item.RentUnit switch
            {
                "Daily" => item.Price * days,
                "Weekly" => item.Price * (decimal)Math.Ceiling(days / 7.0),
                "Monthly" => item.Price * (decimal)Math.Ceiling(days / 30.0),
                _ => item.Price * days
            };

            var rentalRequest = new RentalRequest
            {
                ItemId = item.Id,
                RenteeId = renteeId,
                StartDate = request.FromDate,
                EndDate = request.ToDate,
                TotalPrice = totalPrice,
                CreatedAt = DateTime.UtcNow,
                rentalRequestStatus = RequestStatus.Pending
            };

            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            await repo.AddAsync(rentalRequest);
            await _unitOfWork.SaveChangesAsync();

            await _notificationService.SendToUserAsync(
            item.Owner.Id,
            "طلب استئجار جديد",
            $"طلب استئجار المنتج {item.Name}",
            new Dictionary<string, string>
            {
                { "type", "NEW-REQUEST" },
                { "requestId", rentalRequest.Id.ToString() },
                { "itemId", item.Id.ToString() },
                { "titleAr", "طلب إيجار جديد!" },
                { "titleEn", "new rental request!" },
                { "bodyAr", $"طلب المستخدم {rentee.FullName} استئجار المنتج {item.Name}" },
                { "bodyEn", $"the user {rentee.FullName} has requested to rent your item {item.Name}" }
            }
                );

            var response = new RentalRequestDetailsDTO
            {
                ItemId = item.Id,
                ItemImages = item.Images.Select(i => i.Url),
                ItemCondition = item.Condition.ToString(),
                ItemName = item.Name,
                ItemRate = item.AverageRate,
                FromDate = request.FromDate,
                ToDate = request.ToDate,
                RenteeId = renteeId,
                RenteeName = rentee.FullName,
                Governorate = rentee.Address.Governorate,
                City = rentee.Address.City,
                Street = rentee.Address.Street,
                PhoneNumber = rentee.PhoneNumber,
                Email = rentee.Email,
                OwnerId = item.Owner.Id,
                OwnerName = item.Owner.FullName,
                Price = item.Price,
                Insurance = item.Insurance,
                RentUnit = item.RentUnit,
                TotalPrice = totalPrice + item.Insurance,
                Status = RequestStatus.Pending.ToString()
            };

            return Result<RentalRequestDetailsDTO>.Success(response, "تم إرسال الطلب بنجاح", "Request sent successfully");
        }

    }
    
}
