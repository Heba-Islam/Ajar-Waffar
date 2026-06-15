using Ajar_Waffer.Domain.Entities.RentalRequestModule;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared.DTOs.RentalRequestDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Ajar_Waffer.Presentation.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RentalRequestsController : ApiBaseController
    {
        private readonly IRentalRequestService _rentalRequestService;

        public RentalRequestsController(IRentalRequestService rentalRequestService)
        {
            _rentalRequestService = rentalRequestService;
        }

        [HttpPost]
        public async Task<IActionResult> SendRequest([FromBody] CreateARequestDTO request)
        {
            var renteeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (renteeId is null) return Unauthorized();

            var result = await _rentalRequestService.SendRequestAsync(request, renteeId);
            return HandleResult(result);
        }

        [HttpGet("received")]
        public async Task<IActionResult> GetReceivedRequests(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] RequestStatus? status = null)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ownerId is null) return Unauthorized();

            var result = await _rentalRequestService.GetReceivedRequestsAsync(
                ownerId, pageIndex, pageSize, status);
            return HandleResult(result);
        }

        [HttpGet("sent")]
        public async Task<IActionResult> GetSentRequests(
        [FromQuery] int pageIndex = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] RequestStatus? status = null)
        {
            var renteeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (renteeId is null) return Unauthorized();

            var result = await _rentalRequestService.GetSentRequestsAsync(
                renteeId, pageIndex, pageSize, status);
            return HandleResult(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRequestById(int id)
        {
            var requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (requesterId is null) return Unauthorized();

            var result = await _rentalRequestService.GetRequestByIdAsync(id, requesterId);
            return HandleResult(result);
        }

        [HttpPatch("{id:int}/accept")]
        public async Task<IActionResult> AcceptRequest(int id)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ownerId is null) return Unauthorized();

            var result = await _rentalRequestService.AcceptRequestAsync(id, ownerId);
            return HandleResult(result);
        }

        [HttpPatch("{id:int}/decline")]
        public async Task<IActionResult> DeclineRequest(int id)
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ownerId is null) return Unauthorized();

            var result = await _rentalRequestService.DeclineRequestAsync(id, ownerId);
            return HandleResult(result);
        }

        [HttpPatch("{id:int}/cancel")]
        public async Task<IActionResult> CancelRequest(int id)
        {
            var renteeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (renteeId is null) return Unauthorized();

            var result = await _rentalRequestService.CancelRequestAsync(id, renteeId);
            return HandleResult(result);
        }

        [HttpPatch("{id:int}/complete")]
        public async Task<IActionResult> CompleteRequest(int id)
        {
            var result = await _rentalRequestService.CompleteRequestAsync(id);
            return HandleResult(result);
        }

        [HttpGet("rentee-rental-count")]
        public async Task<IActionResult> GetRentalCountByRenteeId()
        {
            var renteeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (renteeId is null) return Unauthorized();

            var result = await _rentalRequestService.GetNumberOfRentalsbyRenteeId(renteeId);
            return HandleResult(result);
        }

        [HttpGet("Owner-rental-count")]
        public async Task<IActionResult> GetRentalCountByOwnerId()
        {
            var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ownerId is null) return Unauthorized();

            var result = await _rentalRequestService.GetNumberOfRentalsbyOwnerId(ownerId);
            return HandleResult(result);
        }


    }
}
