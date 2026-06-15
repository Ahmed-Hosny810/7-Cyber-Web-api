using ECommerce.Application.Dtos;
using ECommerce.Application.Features.Order;
using ECommerce.Application.Interfaces.Service;
using ECommerce.Application.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_CleanArch.Controllers
{
    [Route("[controller]")]
    [ApiController]
    //[Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderServiceAsync orderService;

        public OrdersController(IOrderServiceAsync _orderService)
        {
            orderService = _orderService;
        }
        [HttpPost("GetAll/{pageNumber}/{pageSize}")]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult<PagedApiResponse<IEnumerable<OrderDto>>>> GetAll(int pageNumber, int pageSize, [FromBody] OrderIncludes includes)
        {
            var response = await orderService.GetPagedReponseWithDetailsAsync(pageNumber, pageSize,includes);
            return Ok(response);
        }

        [HttpGet("GetById/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> GetById(int id)
        {
            var response = await orderService.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpPost("GetByUserId/{userId}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> GetByUserId(string userId, [FromBody] OrderIncludes includes)
        {
            var response = await orderService.GetByUserIdAsync(userId, includes);
            return Ok(response);
        }

        [HttpPost("Add")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> Add([FromBody] OrderDto newOrder)
        {
            var response = await orderService.AddAsync(newOrder);
            return Ok(response);
        }
        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> Delete(int id)
        {
            var response = await orderService.DeleteAsync(id);
            return Ok(response);
        }
        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<OrderDto>>> Update(int id,[FromBody] OrderDto updatedOrder)
        {
            if (id != updatedOrder.Id)
            {
                return BadRequest("ID mismatch");
            }
            var response = await orderService.UpdateAsync(updatedOrder);
            return Ok(response);
        }
    }
}
