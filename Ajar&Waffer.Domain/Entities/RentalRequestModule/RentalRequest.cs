using Ajar_Waffer.Domain.Entities.IdentityModule;
using Ajar_Waffer.Domain.Entities.ItemModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Domain.Entities.RentalRequestModule
{
    public class RentalRequest : BaseEntity<int>
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalPrice { get; set; } = default!;
        public RequestStatus rentalRequestStatus { get; set; } = default!;

        #region Navigational poperties
        public int ItemId { get; set; }
        public Item Item { get; set; } = default!;

        public string RenteeId { get; set; }= default!;
        public ApplicationUser Rentee { get; set; } = default!;

        #endregion

    }
}
