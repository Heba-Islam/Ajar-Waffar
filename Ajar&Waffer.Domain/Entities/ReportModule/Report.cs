using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Entities.ReportModule.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.ReportModule
{
    public class Report : BaseEntity<int>
    {
        public string Description { get; set; } = null!;
        public ReportType Type { get; set; }
        public ICollection<Attachments> Attachments { get; set; } = [];
        public DateTime CreatedAt { get; set; }

        #region nav properties
        // string FK — matches IdentityUser's string PK
        public string ReporterId { get; set; } = default!;
        public ApplicationUser Reporter { get; set; } = default!;

        public string ReportedUserId { get; set; } = default!;
        public ApplicationUser ReportedUser { get; set; } = default!;
        #endregion
    }
}
