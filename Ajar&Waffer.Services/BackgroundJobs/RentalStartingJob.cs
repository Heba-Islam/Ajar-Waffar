using Ajar_Waffer.Domain.Entities.ItemModule;
using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using Ajar_Waffer.Domain.Interfaces;
using Ajar_Waffer.Services.SpecificationServices;
using Ajar_Waffer.ServicesAbstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services.BackgroundJobs
{
    public class RentalStartingJob
    {
        private readonly IUnitOfWork _uow;

        public RentalStartingJob(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task ExecuteAsync()
        {
            var spec = new BeginingRentalRequestsSpecification();
            var startingRequests = await _uow.GetRepository<RentalRequest, int>().GetAllAsync(spec);
            foreach (var request in startingRequests)
            {
                request.Item.IsAvailable = false;
                _uow.GetRepository<Item, int>().Update(request.Item);
            }
            await _uow.SaveChangesAsync();
        }
    }

    public class BeginingRentalRequestsSpecification : BaseSpecification<RentalRequest, int>
    {
        public BeginingRentalRequestsSpecification()
            : base(r => r.rentalRequestStatus == RequestStatus.Approved &&
            r.StartDate == DateOnly.FromDateTime(DateTime.UtcNow))
        {
            AddInclude(r => r.Item);
        }
    }
}
