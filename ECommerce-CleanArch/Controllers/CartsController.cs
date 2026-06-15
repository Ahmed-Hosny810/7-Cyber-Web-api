using ECommerce.Application.Dtos;
using ECommerce.Application.Interfaces.Service;
using ECommerce.Application.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce_CleanArch.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CartsController : ControllerBase
    {
        private readonly ICartServiceAsync cartService;

        public CartsController(ICartServiceAsync _cartService)
        {
            cartService = _cartService;
        }
        [HttpGet("GetAll/{pageNumber}/{pageSize}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<PagedApiResponse<IEnumerable<CartDto>>>> GetAll(int pageNumber, int pageSize)
        {
            var response = await cartService.GetPagedReponseAsync(pageNumber, pageSize);
            return Ok(response);
        }

        [HttpGet("GetById/{cartId:alpha}")]
        public async Task<ActionResult<ApiResponse<CartDto>>> GetById(int cartId)
        {
            var response = await cartService.GetByIdAsync(cartId);
            return Ok(response);
        }

        [HttpGet("GetByUserId/{userId}")]
        public async Task<ActionResult<ApiResponse<CartDto>>> GetByUserId(string userId)
        {
            var response = await cartService.GetByUserIdAsync(userId);
            return Ok(response);
        }

        [HttpPost("Add")]
        public async Task<ActionResult<ApiResponse<CartDto>>> Add([FromBody] CartDto newCart)
        {
            var response = await cartService.AddAsync(newCart);
            return Ok(response);
        }
        [HttpDelete("Delete/{id}")]
        public async Task<ActionResult<ApiResponse<CartDto>>> Delete(int id)
        {
            var response = await cartService.DeleteAsync(id);
            return Ok(response);
        }
        [HttpPut("Update/{id}")]
        public async Task<ActionResult<ApiResponse<CartDto>>> Update(int id ,[FromBody] CartDto updatedCart)
        {
            if (id != updatedCart.Id)
            {
                return BadRequest("ID mismatch");
            }
            var response = await cartService.UpdateAsync(updatedCart);
            return Ok(response);
        }
    }
}
