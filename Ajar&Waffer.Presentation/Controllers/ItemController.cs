using Ajar_Waffer.Presentation.Attributes;
using Ajar_Waffer.ServicesAbstraction;
using Ajar_Waffer.Shared;
using Ajar_Waffer.Shared.DTOs.ItemDTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
        public class ItemsController : ApiBaseController
    {
            private readonly IItemService _itemService;

            public ItemsController(IItemService itemService)
            {
                _itemService = itemService;
            }

            // ─────────────────────────────────────────
            // GET /api/items
            // ─────────────────────────────────────────
            [HttpGet]
            [RedisCache]
            public async Task<IActionResult> GetAllItems([FromQuery] ItemQueryParams p)
            {
                var result = await _itemService.GetAllItemsAsync(p);
                return HandleResult(result);
            }

        // ─────────────────────────────────────────
        // GET /api/items/{id}
        // ─────────────────────────────────────────
        [HttpGet("{id:int}")]
            public async Task<IActionResult> GetItemById(int id)
            {
                var result = await _itemService.GetItemByIdAsync(id);
                return HandleResult(result);
        }

        // ─────────────────────────────────────────
        // POST /api/items
        // ─────────────────────────────────────────
        [HttpPost]
            [Authorize]
            public async Task<IActionResult> CreateItem([FromForm] AddItemDTO request)
            {
                var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (ownerId is null)
                    return Unauthorized();

                var result = await _itemService.AddItemAsync(request, ownerId);
                return HandleResult(result);
        }

        // ─────────────────────────────────────────
        // PUT /api/items/{id}
        // ─────────────────────────────────────────
        [HttpPut("{id:int}")]
            [Authorize]
            public async Task<IActionResult> UpdateItem(int id, [FromForm] UpdateItemDTO request)
            {
                var requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (requesterId is null)
                    return Unauthorized();

                var result = await _itemService.UpdateItemAsync(id, request, requesterId);
                return HandleResult(result);
            }

            // ─────────────────────────────────────────
            // DELETE /api/items/{id}
            // ─────────────────────────────────────────
            [HttpDelete("{id:int}")]
            [Authorize]
            public async Task<IActionResult> DeleteItem(int id)
            {
                var requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (requesterId is null)
                    return Unauthorized();

                var result = await _itemService.DeleteItemAsync(id, requesterId);
                return HandleResult(result);

        }

        // ─────────────────────────────────────────
        // PATCH /api/items/{id}/availability
        // ─────────────────────────────────────────
        [HttpPatch("{id:int}/availability")]
            [Authorize]
            public async Task<IActionResult> ToggleAvailability(int id)
            {
                var requesterId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (requesterId is null)
                    return Unauthorized();

                var result = await _itemService.ToggleAvailabilityAsync(id, requesterId);
                return HandleResult(result);
        }

        // ─────────────────────────────────────────
        // GET /api/items/my-listings
        // ─────────────────────────────────────────
        [HttpGet("my-listings")]
            [Authorize]
            [RedisCache]
            public async Task<IActionResult> GetMyListings([FromQuery] ItemQueryParams p)
            {
                var ownerId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                if (ownerId is null)
                    return Unauthorized();

                var result = await _itemService.GetMyListingsAsync(p, ownerId);
                return HandleResult(result);
        }
    }
    }

