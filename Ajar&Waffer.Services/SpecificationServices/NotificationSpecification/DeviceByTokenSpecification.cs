using Ajar_Waffer.Domain.Entities.NotificationModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.SpecificationServices.NotificationSpecification
{
    public class DeviceByTokenSpecification : BaseSpecification<UserDevice,int>
    {
        public DeviceByTokenSpecification(string fcmToken)
        : base(d => d.FcmToken == fcmToken) { }
    }
}
