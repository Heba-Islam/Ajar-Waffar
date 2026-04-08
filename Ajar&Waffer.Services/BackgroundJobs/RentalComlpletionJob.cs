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
    public class RentalCompletionJob
    {
        private readonly IUnitOfWork _uow;
        private readonly IRentalRequestService _requestService;

        public RentalCompletionJob(IUnitOfWork uow, IRentalRequestService requestService)
        {
            _uow = uow;
            _requestService = requestService;
        }

        public async Task ExecuteAsync()
        {
            var spec = new ExpiredAcceptedRequestsSpecification();
            var expiredRequests = await _uow.GetRepository<RentalRequest, int>().GetAllAsync(spec);

            foreach (var request in expiredRequests)
                await _requestService.CompleteRequestAsync(request.Id);
        }
    }

    // Spec for expired accepted requests
    public class ExpiredAcceptedRequestsSpecification : BaseSpecification<RentalRequest, int>
    {
        public ExpiredAcceptedRequestsSpecification()
            : base(r => r.rentalRequestStatus == RequestStatus.Approved &&
                        r.EndDate < DateOnly.FromDateTime(DateTime.UtcNow))
        {
            AddInclude(r => r.Item);
            AddInclude(r => r.Item.Owner);
        }
    }

   
}
