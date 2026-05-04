using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.DTOs.ReportDTO;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ReportController : ApiBaseController
    {
        private readonly IReportService _reportService;

        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }
        //POST: api/report/addreport
        [HttpPost("AddReport")]
        public async Task<IActionResult> CreateReport([FromForm] CreateReportDTO dto)
        {
            var reporterId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (reporterId is null)
                return Unauthorized();

            var result = await _reportService.CreateReportAsync(reporterId, dto);
            return HandleResult(result);
        }

        //GET: api/report/getreportbyid/{reportId}
        [HttpGet("GetReportById/{reportId:int}")]
        public async Task<IActionResult> GetReportById(int reportId)
        {
            var result = await _reportService.GetReportByIdAsync(reportId);
            return HandleResult(result);
        }
        //GET: api/report/getreportsbyreporteduserid/{reportedUserId}
        [HttpGet("GetReportsByReportedUserId/{reportedUserId}")]
        public async Task<IActionResult> GetReportsByReportedUserId(string reportedUserId)
        {
            var result = await _reportService.GetReportsAgainstUserAsync(reportedUserId);
            return HandleResult(result);
        }
        //GET: api/report/getreportsbyreporteruserid/{reporterUserId}
        [HttpGet("GetReportsByReporterUserId/{reporterUserId}")]
        public async Task<IActionResult> GetReportsByReporterUserId(string reporterUserId)
        {
            var result = await _reportService.GetReportsMadeByUserAsync(reporterUserId);
            return HandleResult(result);
        }

        //GET: api/report/getallreports(params)
        [HttpGet("GetAllReports")]
        public async Task<IActionResult> GetAllReports([FromQuery] ReportQueryParams p)
        {
            var result = await _reportService.GetAllReportsAsync(p);
            return HandleResult(result);
        }

        //DELETE: api/report/deletereport/{reportId}/{reporterId}
        [HttpDelete("DeleteReport/{reportId:int}/{reporterId}")]
        public async Task<IActionResult> DeleteReport(int reportId,string reporterId)
        {
            var result = await _reportService.DeleteReportAsync(reportId, reporterId);
            return HandleResult(result);
        }
    }
}
