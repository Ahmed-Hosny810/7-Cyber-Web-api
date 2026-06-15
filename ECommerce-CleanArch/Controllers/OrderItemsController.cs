using ECommerce.Application.Dtos;
using ECommerce.Application.Interfaces.Service;
using ECommerce.Application.Wrappers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_CleanArch.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderItemsController : ControllerBase
    {
        private readonly IOrderItemServiceAsync orderItemService;

        public OrderItemsController(IOrderItemServiceAsync _orderItemService)
        {
            orderItemService = _orderItemService;
        }
        [HttpGet("GetAll/{pageNumber}/{pageSize}")]
       
        public async Task<ActionResult<PagedApiResponse<IEnumerable<OrderItemDto>>>> GetAllPaged(int pageNumber, int pageSize)
        {
            var response = await orderItemService.GetPagedReponseAsync(pageNumber, pageSize);
            return Ok(response);
        }
        [HttpGet("GetItemsByOrderId/{orderId}")]
        public async Task<ActionResult<PagedApiResponse<IEnumerable<OrderItemDto>>>> GetItemsByOrderId(int orderId)
        {
            var response = await orderItemService.GetItemsByOrderIdAsync(orderId);
            return Ok(response);
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<ApiResponse<OrderItemDto>>> GetById(int id)
        {
            var response = await orderItemService.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpPost("Add")]
        public async Task<ActionResult<ApiResponse<OrderItemDto>>> Add([FromBody] OrderItemDto newOrderItem)
        {
            var response = await orderItemService.AddAsync(newOrderItem);
            return Ok(response);
        }
        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult<ApiResponse<OrderItemDto>>> Delete(int orderId,int productId)
        {
            var response = await orderItemService.DeleteItemAsync(orderId,productId);
            return Ok(response);
        }
        [HttpPut("Update/{id}")]
        public async Task<ActionResult<ApiResponse<OrderItemDto>>> Update(int id,[FromBody] OrderItemDto updatedOrderItem)
        {
            if (id != updatedOrderItem.Id)
            {
                return BadRequest("ID mismatch");
            }
            var response = await orderItemService.UpdateAsync(updatedOrderItem);
            return Ok(response);
        }
    }
}
