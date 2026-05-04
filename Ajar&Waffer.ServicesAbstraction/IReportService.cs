using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.ReportDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IReportService
    {
        Task<Result<ReportResponseDTO>> CreateReportAsync(string reporterId, CreateReportDTO dto);
        Task<Result<PaginatedResult<ReportResponseDTO>>> GetReportsAgainstUserAsync(string reportedUserId);
        Task<Result<PaginatedResult<ReportResponseDTO>>> GetReportsMadeByUserAsync(string reporterId);
        Task<Result<ReportResponseDTO>> GetReportByIdAsync(int reportId);
        Task<Result<bool>> DeleteReportAsync(int reportId, string requesterId);
        Task<Result<PaginatedResult<ReportResponseDTO>>> GetAllReportsAsync(ReportQueryParams queryParams);
    }
}
