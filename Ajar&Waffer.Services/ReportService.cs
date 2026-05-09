using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Entities.ReportModule;
using Ajar_Waffer.Domain.Entities.ReportModule.enums;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Persistence.Data.DbContexts;
using Ajar_Waffer.Services.SpecificationServices.ReportSpecification;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.ItemDTOs;
using Ajar_Waffer.Shared.DTOs.ReportDTO;
using Ajar_Waffer.Shared.Helpers;
using CloudinaryDotNet.Actions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class ReportService : IReportService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Ajar_WafferDbContext _context;
        private readonly IFileStorageService _fileStorageService;

        public ReportService(IUnitOfWork unitOfWork , Ajar_WafferDbContext context , IFileStorageService fileStorageService)
        {
            _unitOfWork = unitOfWork;
            _context = context;
            _fileStorageService = fileStorageService;
        }

        public async Task<Result<ReportResponseDTO>> CreateReportAsync(string reporterId, CreateReportDTO dto)
        {
            var reporter = _context.Users.Find(reporterId);
            if (reporter == null)
            {
                return Result<ReportResponseDTO>.Failure(null, "المستخدم المبلغ غير موجود", "Reporter user not found", 404);
            }
            if(reporterId == dto.ReportedUserId)
            {
                return Result<ReportResponseDTO>.Failure(null, "لا يمكنك الإبلاغ عن نفسك", "You cannot report yourself", 400);
            }

            var reportedUser = _context.Users.Find(dto.ReportedUserId);
            if (reportedUser == null)
            {
                return Result<ReportResponseDTO>.Failure(null, "المستخدم المبلغ عنه غير موجود", "Reported user not found", 404);
            }
            var reportType = ArabicMapper.MapReportType(dto.Type);
            var report = new Report
            {
                Description = dto.Description,
                Type = Enum.TryParse<ReportType>(reportType, true, out var parsedReportType) ? parsedReportType : ReportType.Other,
                ReporterId = reporterId,
                ReportedUserId = dto.ReportedUserId,
                CreatedAt = DateTime.UtcNow,
                
            };
            if(dto.Attachment is not null && dto.Attachment.Any())
            {
                foreach (var file in dto.Attachment)
                {
                    var uploadResult = await _fileStorageService.UploadImageAsync(file,"Reports");
                    if (!uploadResult.IsSuccess)
                        return Result<ReportResponseDTO>.Failure(
                           null,
                            "فشل رفع الصورة",
                            "Image upload failed",
                            500
                        );

                    report.Attachments.Add( new Attachments
                    {
                        Url = uploadResult.Data!.Url!,
                        PublicId = uploadResult.Data!.PublicId!
                    }
                    );
                }
            }

            await _unitOfWork.GetRepository<Report,int>().AddAsync(report);
            await _unitOfWork.SaveChangesAsync();
            return await GetReportByIdAsync(report.Id);
        }

        public async Task<Result<bool>> DeleteReportAsync(int reportId, string requesterId)
        {
            var reportSpec = new ReportByIdSpecification(reportId);
            var repo = _unitOfWork.GetRepository<Report,int>();
            var report = await repo.GetByIdAsync(reportSpec);
            if(report is null)
            {
                return Result<bool>.Failure(null, "التقرير غير موجود", "Report not found", 404);
            }
            if(report.ReporterId != requesterId)
            {
                return Result<bool>.Failure(null, "ليس لديك صلاحية حذف هذا التقرير", "You do not have permission to delete this report", 403);
            }
            repo.Delete(report);
            await _unitOfWork.SaveChangesAsync();
            return Result<bool>.Success(true, "تم حذف التقرير بنجاح", "Report deleted successfully", 200);
        }

        public async Task<Result<PaginatedResult<ReportResponseDTO>>> GetAllReportsAsync(ReportQueryParams p)
        {
            var spec = new ReportSpecification(p);
            var countSpec = new ReportCountSpecification(p);

            var repo = _unitOfWork.GetRepository<Report,int>();
            var report = await repo.GetAllAsync(spec);
            var count= await repo.CountAsync(countSpec);

            var reportResponses = report.Select(r => new ReportResponseDTO
            {
                Id = r.Id,
                Description = r.Description,
                Type = r.Type.ToString(),
                AuthorId = r.ReporterId,
                AuthorName = r.Reporter.UserName,
                AuthorImageUrl = r.Reporter.ImageUrl,
                AuthorImagePublicId = r.Reporter.ImagePublicId,
                AttachmentUrls = r.Attachments.Select(a => a.Url),
                CreatedAt = r.CreatedAt,
                ReportedUserId = r.ReportedUserId,
                ReportedUserName = r.ReportedUser.UserName,
                ReportedUserImageUrl = r.ReportedUser.ImageUrl,
                ReportedUserImagePublicId = r.ReportedUser.ImagePublicId,
                ReportedUserEmail = r.ReportedUser.Email
            }).ToList();

            return Result<PaginatedResult<ReportResponseDTO>>
                .Success(new PaginatedResult<ReportResponseDTO>
                (p.PageIndex , p.PageSize, count, reportResponses),
                "تم جلب البلاغات بنجاح",
                "Reports retrieved successfully", 200);

        }

        public async Task<Result<ReportResponseDTO>> GetReportByIdAsync(int reportId)
        {
            var reportSpec = new ReportByIdSpecification(reportId);
            var report = await  _unitOfWork.GetRepository<Report,int>().GetByIdAsync(reportSpec);
            if (report == null)
            {
                return Result<ReportResponseDTO>.Failure(null, "التقرير غير موجود", "Report not found", 404);
            }

            var reportResponse = new ReportResponseDTO
            {
                Id = report.Id,
                Description = report.Description,
                Type = report.Type.ToString(),
                AuthorId = report.ReporterId,
                AuthorName = report.Reporter.UserName,
                AuthorImageUrl = report.Reporter.ImageUrl,
                AuthorImagePublicId = report.Reporter.ImagePublicId,
                AttachmentUrls = report.Attachments.Select(a => a.Url),
                CreatedAt = report.CreatedAt,
                ReportedUserId = report.ReportedUserId,
                ReportedUserName = report.ReportedUser.UserName,
                ReportedUserImageUrl = report.ReportedUser.ImageUrl,
                ReportedUserImagePublicId = report.ReportedUser.ImagePublicId,
                ReportedUserEmail = report.ReportedUser.Email
            };
            return Result<ReportResponseDTO>.Success(reportResponse, "تم جلب البلاغ بنجاح", "Report retrieved successfully", 200);

        }

        public async Task<Result<PaginatedResult<ReportResponseDTO>>> GetReportsAgainstUserAsync(string reportedUserId)
        {
            var queryParams = new ReportQueryParams
            {
                ReportedUserId = reportedUserId,
                PageIndex = 1,
                PageSize = 20
            };
            return await GetAllReportsAsync(queryParams);
        }

        public async Task<Result<PaginatedResult<ReportResponseDTO>>> GetReportsMadeByUserAsync(string reporterId)
        {
            var queryParams = new ReportQueryParams
            {
                ReporterId = reporterId,
                PageIndex = 1,
                PageSize = 20
            };
            return await GetAllReportsAsync(queryParams);
        }
    }
}
