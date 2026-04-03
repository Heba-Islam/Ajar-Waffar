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
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public decimal TotalPrice { get; set; } = default!;
        public RequestStatus rentalRequestStatus { get; set; } = default!;

        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? City { get; set; }
        public string? Street { get; set; }
        public string? Governorate { get; set; }
        public string? Email { get; set; }

        #region Navigational poperties
        public int ItemId { get; set; }
        public Item Item { get; set; } = default!;

        public string RenteeId { get; set; }= default!;
        public ApplicationUser Rentee { get; set; } = default!;

        #endregion

    }
}
