using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.RentalRequestDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Services
{
    public class RentalRequestService : IRentalRequestService
    {
        public Task<Result<bool>> AcceptRequestAsync(int id, string ownerId)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> CancelRequestAsync(int id, string renteeId)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> CompleteRequestAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Result<bool>> DeclineRequestAsync(int id, string ownerId)
        {
            throw new NotImplementedException();
        }

        public Task<Result<PaginatedResult<OwnerRequestSummaryDTO>>> GetReceivedRequestsAsync(string ownerId, int pageIndex, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<Result<RentalRequestDetailsDTO>> GetRequestByIdAsync(int id, string requesterId)
        {
            throw new NotImplementedException();
        }

        public Task<Result<PaginatedResult<RentalRequestSummaryDTO>>> GetSentRequestsAsync(string renteeId, int pageIndex, int pageSize)
        {
            throw new NotImplementedException();
        }

        public Task<Result<RentalRequestDetailsDTO>> SendRequestAsync(CreateARequestDTO request, string renteeId)
        {
            throw new NotImplementedException();
        }
    }
}
