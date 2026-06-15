using Ajar_Waffer.Domain.Entities.NotificationModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.NotificationSpecification
{
    public class UserDeviceByUserSpecification:BaseSpecification<UserDevice,int>
    {
        public UserDeviceByUserSpecification(string userId)
            : base(d => d.UserId == userId)
        {
            AddOrderByDescending(d => d.LastSeenAt);
            ApplyPaging(1, 1); // الجهاز الأخير بس
        }
    }
}
