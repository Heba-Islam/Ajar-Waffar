using Ajar_Waffer.Domain.Entities.ReportModule;
using Ajar_Waffer.Domain.Entities.ReportModule.enums;
using Ajar_Waffer.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ReportSpecification
{
    public class ReportCountSpecification : BaseSpecification<Report, int>
    {
        public ReportCountSpecification(ReportQueryParams queryParams) : base(
            r=> 
            (string.IsNullOrEmpty(queryParams.ReportType) || r.Type == Enum.Parse<ReportType>(queryParams.ReportType)) 
            && (string.IsNullOrEmpty(queryParams.ReporterId) || r.ReporterId == queryParams.ReporterId)
            && (string.IsNullOrEmpty(queryParams.ReportedUserId) || r.ReportedUserId == queryParams.ReportedUserId)
            )
        {
        }
    }
}
