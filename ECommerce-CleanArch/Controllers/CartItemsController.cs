using ECommerce.Application.Dtos;
using ECommerce.Application.Interfaces.Service;
using ECommerce.Application.Wrappers;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_CleanArch.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CartItemsController : ControllerBase
    {
        private readonly ICartItemServiceAsync cartItemService;

        public CartItemsController(ICartItemServiceAsync _cartItemService)
        {
            cartItemService = _cartItemService;
        }
        [HttpGet("GetAll/{pageNumber}/{pageSize}")]
        public async Task<ActionResult<PagedApiResponse<IEnumerable<CartItemDto>>>> GetAll(int pageNumber, int pageSize)
        {
            var response = await cartItemService.GetPagedReponseAsync(pageNumber, pageSize);
            return Ok(response);
        }

        [HttpGet("GetById/{id}")]
        public async Task<ActionResult<ApiResponse<CartItemDto>>> GetById(int id)
        {
            var response = await cartItemService.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpPost("Add")]
        public async Task<ActionResult<ApiResponse<CartItemDto>>> Add([FromBody] CartItemDto newCartItem)
        {
            var response = await cartItemService.AddAsync(newCartItem);
            return Ok(response);
        }
        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult<ApiResponse<CartItemDto>>> Delete(int id)
        {
            var response = await cartItemService.DeleteAsync(id);
            return Ok(response);
        }
        [HttpPut("Update/{id}")]
        public async Task<ActionResult<ApiResponse<CartItemDto>>> Update(int id,[FromBody] CartItemDto updatedCartItem)
        {
            if (id != updatedCartItem.Id)
            {
                return BadRequest("ID mismatch");
            }
            var response = await cartItemService.UpdateAsync(updatedCartItem);
            return Ok(response);
        }
    }
}
