using Ajar_Waffer.Domain.Entities.NotificationModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.NotificationSpecification
{
    public class AllUserDevicesSpecification : BaseSpecification<UserDevice,int> 
    {
        public AllUserDevicesSpecification(string userId)
        : base(d => d.UserId == userId && d.IsActive) { }
    }
}
