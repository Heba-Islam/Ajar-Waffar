using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.RentalRequestModule
{
    public enum RequestStatus
    {   
        Pending,
        Approved,
        Rejected,
        Cancelled,
        Completed
    }
}
