using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.ItemModule.Enums;
using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Ajar_Waffer.Services.SpecificationServices.ItemSpecification;
using Ajar_Waffer.Services.SpecificationServices.RequestSpecification;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.RentalRequestDTOs;
using Ajar_Waffer.Shared.Notifications;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace Ajar_Waffer.Services
{
    public class RentalRequestService : IRentalRequestService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly INotificationService _notificationService;
        private readonly Ajar_WafferDbContext _context;

        public RentalRequestService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            INotificationService notificationService,
            Ajar_WafferDbContext context)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _notificationService = notificationService;
            _context = context;
        }

        // ── Accept ────────────────────────────────────────────────

        public async Task<Result<bool>> AcceptRequestAsync(int id, string ownerId)
        {
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var request = await repo.GetByIdAsync(new RequestByIdSpecification(id));

            if (request is null)
                return Result<bool>.Failure(
                    [Error.NotFound(ErrorCodes.RentalRequestNotFound,
                        "الطلب غير موجود", "Request not found")],
                    "الطلب غير موجود", "Request not found", 404);

            if (request.Item.Owner.Id != ownerId)
                return Result<bool>.Failure(
                    [Error.Unauthorized(ErrorCodes.ItemUnauthorized,
                        "ليس لديك صلاحية قبول هذا الطلب",
                        "You are not authorized to accept this request")],
                    "ليس لديك صلاحية", "Unauthorized", 401);

            if (request.rentalRequestStatus != RequestStatus.Pending)
                return Result<bool>.Failure(
                    [Error.Validation(ErrorCodes.ValidationError,
                        "لا يمكنك قبول طلب إلا إذا كانت حالته قيد الموافقة",
                        "Only pending requests can be accepted")],
                    "حالة الطلب غير صالحة", "Invalid request status");

            if (DateTime.UtcNow > request.StartDate.ToDateTime(TimeOnly.MinValue))
                return Result<bool>.Failure(
                    [Error.Validation(ErrorCodes.ValidationError,
                        "لا يمكنك قبول طلب يبدأ في تاريخ سابق",
                        "Start date cannot be in the past")],
                    "تاريخ البدء غير صالح", "Invalid start date");

            // ── Overlap check: هل في طلب approved تاني على نفس الـ item في نفس الفترة؟
            var overlapSpec = new OverlappingApprovedRequestSpecification(
                request.ItemId,
                request.StartDate,
                request.EndDate,
                excludeRequestId: id);

            var hasOverlap = await repo.CountAsync(overlapSpec) > 0;

            if (hasOverlap)
                return Result<bool>.Failure(
                    [Error.Validation(ErrorCodes.ValidationError,
                        "هذا العنصر محجوز بالفعل في نفس الفترة الزمنية",
                        "This item is already booked for the selected period")],
                    "العنصر محجوز", "Item already booked", 409);

            // ── القبول
            request.rentalRequestStatus = RequestStatus.Approved;

            if (DateTime.UtcNow >= request.StartDate.ToDateTime(TimeOnly.MinValue))
                request.Item.IsAvailable = false;

            repo.Update(request);

            // ── رفض تلقائي لباقي الطلبات المتعارضة وإبلاغ أصحابها
            var conflictingSpec = new OverlappingApprovedRequestSpecification(
                request.ItemId,
                request.StartDate,
                request.EndDate,
                excludeRequestId: id);

            var allConflicting = await repo.GetAllAsync(
                new OverlappingPendingRequestSpecification(
                    request.ItemId,
                    request.StartDate,
                    request.EndDate,
                    excludeRequestId: id));

            foreach (var conflict in allConflicting)
            {
                conflict.rentalRequestStatus = RequestStatus.Rejected;
                repo.Update(conflict);
            }

            await _unitOfWork.SaveChangesAsync();

            // ── Notification للمستأجر المقبول
            await _notificationService.SendToUserAsync(
                request.RenteeId,
                NotificationTemplates.RequestAccepted(
                    request.Item.Name,
                    id.ToString()));

            // ── Notification للمستأجرين المرفوضين تلقائياً
            foreach (var conflict in allConflicting)
            {
                await _notificationService.SendToUserAsync(
                    conflict.RenteeId,
                    NotificationTemplates.RequestAutoRejected(
                        conflict.Item.Name,
                        conflict.Id.ToString()));
            }

            return Result<bool>.Success(true, "تم قبول الطلب بنجاح", "Request accepted successfully");
        }

        // ── Decline ───────────────────────────────────────────────

        public async Task<Result<bool>> DeclineRequestAsync(int id, string ownerId)
        {
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var request = await repo.GetByIdAsync(new RequestByIdSpecification(id));

            if (request is null)
                return Result<bool>.Failure(
                    [Error.NotFound(ErrorCodes.RentalRequestNotFound,
                        "الطلب غير موجود", "Request not found")],
                    "الطلب غير موجود", "Request not found", 404);

            if (request.Item.Owner.Id != ownerId)
                return Result<bool>.Failure(
                    [Error.Unauthorized(ErrorCodes.RentalRequestUnauthorized,
                        "ليس لديك صلاحية رفض هذا الطلب",
                        "You are not authorized to decline this request")],
                    "ليس لديك صلاحية", "Unauthorized", 401);

            if (request.rentalRequestStatus != RequestStatus.Pending)
                return Result<bool>.Failure(
                    [Error.Validation(ErrorCodes.ValidationError,
                        "لا يمكنك رفض طلب إلا إذا كانت حالته قيد الموافقة",
                        "Only pending requests can be declined")],
                    "حالة الطلب غير صالحة", "Invalid request status");

            request.rentalRequestStatus = RequestStatus.Rejected;
            repo.Update(request);
            await _unitOfWork.SaveChangesAsync();

            await _notificationService.SendToUserAsync(
                request.RenteeId,
                NotificationTemplates.RequestDeclined(
                    request.Item.Name,
                    id.ToString()));

            return Result<bool>.Success(true, "تم رفض الطلب", "Request declined");
        }

        // ── Cancel ────────────────────────────────────────────────

        public async Task<Result<bool>> CancelRequestAsync(int id, string renteeId)
        {
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var request = await repo.GetByIdAsync(id);

            if (request is null)
                return Result<bool>.Failure(
                    [Error.NotFound(ErrorCodes.RentalRequestNotFound,
                        "الطلب غير موجود", "Request not found")],
                    "الطلب غير موجود", "Request not found", 404);

            if (request.RenteeId != renteeId)
                return Result<bool>.Failure(
                    [Error.Unauthorized(ErrorCodes.RentalRequestUnauthorized,
                        "ليس لديك صلاحية إلغاء هذا الطلب",
                        "You are not authorized to cancel this request")],
                    "ليس لديك صلاحية", "Unauthorized", 401);

            if (request.rentalRequestStatus != RequestStatus.Pending)
                return Result<bool>.Failure(
                    [Error.Validation(ErrorCodes.ValidationError,
                        "لا يمكن إلغاء طلب إلا إذا كان قيد الموافقة",
                        "Only pending requests can be cancelled")],
                    "حالة الطلب غير صالحة", "Invalid request status");

            request.rentalRequestStatus = RequestStatus.Cancelled;
            repo.Delete(request);
            await _unitOfWork.SaveChangesAsync();

            return Result<bool>.Success(true, "تم إلغاء الطلب بنجاح", "Request cancelled successfully");
        }

        // ── Complete ──────────────────────────────────────────────

        public async Task<Result<bool>> CompleteRequestAsync(int id)
        {
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var request = await repo.GetByIdAsync(new RequestByIdSpecification(id));

            if (request is null)
                return Result<bool>.Failure(
                    [Error.NotFound(ErrorCodes.RentalRequestNotFound,
                        "الطلب غير موجود", "Request not found")],
                    "الطلب غير موجود", "Request not found", 404);

            if (request.rentalRequestStatus != RequestStatus.Approved)
                return Result<bool>.Failure(
                    [Error.Validation(ErrorCodes.ValidationError,
                        "لا يمكن إكمال طلب غير مقبول",
                        "Only approved requests can be completed")],
                    "حالة الطلب غير صالحة", "Invalid request status");

            request.rentalRequestStatus = RequestStatus.Completed;
            request.Item.IsAvailable = true;
            repo.Update(request);
            await _unitOfWork.SaveChangesAsync();

            // إبلاغ المستأجر والمالك معاً
            await _notificationService.SendToUserAsync(
                request.RenteeId,
                NotificationTemplates.RentalCompleted(
                    request.Item.Name,
                    id.ToString(),
                    isOwner: false));

            await _notificationService.SendToUserAsync(
                request.Item.OwnerId,
                NotificationTemplates.RentalCompleted(
                    request.Item.Name,
                    id.ToString(),
                    isOwner: true));

            return Result<bool>.Success(true, "تم إكمال الطلب بنجاح", "Request completed successfully");
        }

        // ── Send ──────────────────────────────────────────────────

        public async Task<Result<RentalRequestDetailsDTO>> SendRequestAsync(CreateARequestDTO request, string renteeId)
        {
            if (!request.AgreeToTerms)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Validation(ErrorCodes.DidNotAgreeToRentalTerms,
                        "يجب الموافقة على شروط الإيجار لإرسال الطلب",
                        "You must agree to the rental terms to send the request")],
                    "يجب الموافقة على الشروط", "Terms not agreed", 400);

            if (request.FromDate >= request.ToDate)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Validation(ErrorCodes.ValidationError,
                        "تاريخ البداية يجب أن يكون قبل تاريخ النهاية",
                        "FromDate must be before ToDate")],
                    "تواريخ غير صالحة", "Invalid dates");

            if (request.FromDate.ToDateTime(TimeOnly.MinValue) < DateTime.UtcNow)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Validation(ErrorCodes.ValidationError,
                        "تاريخ البداية لا يمكن أن يكون في الماضي",
                        "FromDate cannot be in the past")],
                    "تاريخ غير صالح", "Invalid date");

            var itemRepo = _unitOfWork.GetRepository<Item, int>();
            var item = await itemRepo.GetByIdAsync(new ItemByIdSpecification(request.ItemId));

            if (item is null)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.NotFound(ErrorCodes.ItemNotFound,
                        "العنصر غير موجود", "Item not found")],
                    "العنصر غير موجود", "Item not found", 404);

            if (item.OwnerId == renteeId)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Validation(ErrorCodes.ValidationError,
                        "لا يمكنك استئجار عنصرك الخاص",
                        "You cannot rent your own item")],
                    "عملية غير مسموح بها", "Operation not allowed");

            if (!item.IsAvailable)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Validation(ErrorCodes.ValidationError,
                        "هذا العنصر غير متاح حالياً",
                        "This item is not available")],
                    "العنصر غير متاح", "Item not available");

            var rentee = await _context.Users
                .Include(u => u.Address)
                .FirstOrDefaultAsync(u => u.Id == renteeId);

            #region rentee validation
            if (rentee is null)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.NotFound(ErrorCodes.UserNotFound,
                        "المستخدم غير موجود", "User not found")],
                    "المستخدم غير موجود", "User not found", 404);

            if (rentee.Address is null)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Validation(ErrorCodes.IncompleteAddress,
                        "عنوان المستأجر غير كامل", "Address incomplete")],
                    "عنوان غير كامل", "Address Incomplete");

            if (rentee.Address.Governorate is null)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Validation(ErrorCodes.IncompleteAddress,
                        "عنوان المستأجر ينقصه المحافظة", "Address is missing governorate")],
                    "عنوان غير كامل", "Missing governorate");

            if (rentee.Address.City is null)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Validation(ErrorCodes.IncompleteAddress,
                        "عنوان المستأجر ينقصه المدينة", "Address is missing city")],
                    "عنوان غير كامل", "Missing city");

            if (rentee.Address.Street is null)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Validation(ErrorCodes.IncompleteAddress,
                        "عنوان المستأجر ينقصه الشارع", "Address is missing street")],
                    "عنوان غير كامل", "Missing street");

            if (rentee.PhoneNumber is null)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Validation(ErrorCodes.IncompleteUserDetails,
                        "رقم هاتف المستأجر غير موجود", "Rentee phone number is missing")],
                    "بيانات غير مكتملة", "Missing phone");

            if (rentee.Email is null)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Validation(ErrorCodes.IncompleteUserDetails,
                        "البريد الإلكتروني للمستأجر غير موجود", "Rentee email is missing")],
                    "بيانات غير مكتملة", "Missing email");
            #endregion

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
                TotalPrice = totalPrice + item.Insurance,
                CreatedAt = DateTime.UtcNow,
                rentalRequestStatus = RequestStatus.Pending
            };

            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            await repo.AddAsync(rentalRequest);
            await _unitOfWork.SaveChangesAsync();

            await _notificationService.SendToUserAsync(
                item.Owner.Id,
                NotificationTemplates.NewRentalRequest(
                    rentee.FullName,
                    item.Name,
                    rentalRequest.Id.ToString()));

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

            return Result<RentalRequestDetailsDTO>.Success(
                response, "تم إرسال الطلب بنجاح", "Request sent successfully");
        }

        // ── Queries ───────────────────────────────────────────────

        public async Task<Result<int>> GetNumberOfRentalsbyOwnerId(string ownerId)
        {
            var count = await _unitOfWork
                .GetRepository<RentalRequest, int>()
                .CountAsync(new OwnerCompletedRentalsCountSpecification(ownerId));

            return Result<int>.Success(count,
                "تم جلب عدد الإيجارات بنجاح", "Rentals count fetched successfully");
        }

        public async Task<Result<int>> GetNumberOfRentalsbyRenteeId(string renteeId)
        {
            var count = await _unitOfWork
                .GetRepository<RentalRequest, int>()
                .CountAsync(new RenteeCompletedRentalsCountSpecification(renteeId));

            return Result<int>.Success(count,
                "تم جلب عدد الإيجارات بنجاح", "Rentals count fetched successfully");
        }

        public async Task<Result<PaginatedResult<OwnerRequestSummaryDTO>>> GetReceivedRequestsAsync(string ownerId, int pageIndex, int pageSize, RequestStatus? status)
        {
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var requests = await repo.GetAllAsync(
                new RequestsReceivedSpecification(ownerId, pageIndex, pageSize, status));
            var count = await repo.CountAsync(
                new RequestsReceivedCountSpecification(ownerId, status));
            var data = _mapper.Map<IEnumerable<OwnerRequestSummaryDTO>>(requests);

            return Result<PaginatedResult<OwnerRequestSummaryDTO>>.Success(
                new PaginatedResult<OwnerRequestSummaryDTO>(pageIndex, pageSize, count, data),
                "تم جلب الطلبات بنجاح", "Requests fetched successfully");
        }

        public async Task<Result<RentalRequestDetailsDTO>> GetRequestByIdAsync(int id, string requesterId)
        {
            var request = await _unitOfWork
                .GetRepository<RentalRequest, int>()
                .GetByIdAsync(new RequestByIdSpecification(id));

            if (request is null)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.NotFound(ErrorCodes.RentalRequestNotFound,
                        "الطلب غير موجود", "Request not found")],
                    "الطلب غير موجود", "Request not found", 404);

            if (request.RenteeId != requesterId && request.Item.OwnerId != requesterId)
                return Result<RentalRequestDetailsDTO>.Failure(
                    [Error.Unauthorized(ErrorCodes.RentalRequestUnauthorized,
                        "ليس لديك صلاحية عرض هذا الطلب",
                        "You are not authorized to view this request")],
                    "ليس لديك صلاحية", "Unauthorized", 401);

            return Result<RentalRequestDetailsDTO>.Success(
                _mapper.Map<RentalRequestDetailsDTO>(request),
                "تم جلب الطلب بنجاح", "Request fetched successfully");
        }

        public async Task<Result<PaginatedResult<RentalRequestSummaryDTO>>> GetSentRequestsAsync(string renteeId, int pageIndex, int pageSize, RequestStatus? status = null)
        {
            var repo = _unitOfWork.GetRepository<RentalRequest, int>();
            var requests = await repo.GetAllAsync(
                new RequestsSentSpecification(renteeId, pageIndex, pageSize, status));
            var count = await repo.CountAsync(
                new RequestsSentCountSpecification(renteeId, status));
            var data = _mapper.Map<IEnumerable<RentalRequestSummaryDTO>>(requests);

            return Result<PaginatedResult<RentalRequestSummaryDTO>>.Success(
                new PaginatedResult<RentalRequestSummaryDTO>(pageIndex, pageSize, count, data),
                "تم احضار الطلبات بنجاح", "Requests fetched successfully");
        }


       
    }
}