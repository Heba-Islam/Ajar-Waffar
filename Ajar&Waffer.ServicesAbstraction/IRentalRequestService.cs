using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.CommonResult;
using Ajar_Waffer.Shared.DTOs.RentalRequestDTOs;
using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.ServicesAbstraction
{
    public interface IRentalRequestService
    {
        //fix dtooooooooooooooooooooooooooooooooooooooooooooooooo
        Task<Result<RentalRequestDetailsDTO>> SendRequestAsync(CreateARequestDTO request, string renteeId);
        Task<Result<PaginatedResult<OwnerRequestSummaryDTO>>> GetReceivedRequestsAsync(string ownerId, int pageIndex, int pageSize, RequestStatus? status);
        Task<Result<PaginatedResult<RentalRequestSummaryDTO>>> GetSentRequestsAsync(string renteeId, int pageIndex, int pageSize, RequestStatus? status = null);
        Task<Result<RentalRequestDetailsDTO>> GetRequestByIdAsync(int id, string requesterId);
        Task<Result<bool>> AcceptRequestAsync(int id, string ownerId);
        Task<Result<bool>> DeclineRequestAsync(int id, string ownerId);
        Task<Result<bool>> CancelRequestAsync(int id, string renteeId);
        Task<Result<bool>> CompleteRequestAsync(int id);
        Task<Result<int>> GetNumberOfRentalsbyRenteeId(string RenteeId);
        Task<Result<int>> GetNumberOfRentalsbyOwnerId(string OwnerId);
    }
}
