using Ajar_Waffer.Domain.Entities.ReportModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.ReportSpecification
{
    public class ReportByIdSpecification : BaseSpecification<Report, int>
    {
        public ReportByIdSpecification(int reportId)
            : base(r => r.Id == reportId)
        {
            AddInclude(r => r.Reporter);
            AddInclude(r => r.ReportedUser);
            AddInclude(r => r.Attachments);
        }
    }
}
