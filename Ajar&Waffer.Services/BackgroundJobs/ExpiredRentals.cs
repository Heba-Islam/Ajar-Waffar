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
    public class RentalsExpirationJob
    {
        private readonly IUnitOfWork _uow;
        private readonly IRentalRequestService _requestService;

        public RentalsExpirationJob(IUnitOfWork uow, IRentalRequestService requestService)
        {
            _uow = uow;
            _requestService = requestService;
        }

        public async Task ExecuteAsync()
        {
            var spec = new ExpiredPendingRequestsSpecification();
            var expiredRequests = await _uow.GetRepository<RentalRequest, int>().GetAllAsync(spec);

            foreach (var request in expiredRequests)
            {
                request.rentalRequestStatus = RequestStatus.Rejected;
                _uow.GetRepository<RentalRequest, int>().Update(request);
            }
            await _uow.SaveChangesAsync();
        }
    }
    public class ExpiredPendingRequestsSpecification : BaseSpecification<RentalRequest, int>
    {
        public ExpiredPendingRequestsSpecification()
            : base(r => r.rentalRequestStatus == RequestStatus.Pending &&
                        r.StartDate <= DateOnly.FromDateTime(DateTime.UtcNow))
        {
            AddInclude(r => r.Item);
            AddInclude(r => r.Item.Owner);
        }
    }
}
