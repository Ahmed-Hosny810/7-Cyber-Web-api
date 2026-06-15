using ECommerce.Application.Dtos;
using ECommerce.Application.Interfaces.Service;
using ECommerce.Application.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace ECommerce_CleanArch.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductServiceAsync productService;
        public ProductsController(IProductServiceAsync _productService)
        {
            productService = _productService;
        }
        [HttpGet("GetAll/{pageNumber}/{pageSize}")]
        public async Task<ActionResult<PagedApiResponse<IEnumerable<ProductDto>>>> GetAll(int pageNumber, int pageSize)
        {
            var response = await productService.GetPagedReponseAsync(pageNumber, pageSize);
            return Ok(response);
        }

        [HttpGet("GetProductsByCategory/{categoryName:alpha}/{pageNumber:int}/{pageSize:int}")]
        public async Task<ActionResult<PagedApiResponse<IEnumerable<ProductDto>>>> GetProductsByCategory(int pageNumber, int pageSize,string categoryName)
        {
            var response = await productService.GetProductsByCategoryNameAsync(categoryName, pageNumber, pageSize);
            return Ok(response);
        }
        [HttpGet("GetNewProducts/{pageNumber:int}/{pageSize:int}")]
        public async Task<ActionResult<PagedApiResponse<IEnumerable<ProductDto>>>> GetNewProducts(int pageNumber, int pageSize)
        {
            var response = await productService.GetNewAddedProductsAsync(pageNumber, pageSize);
            return Ok(response);
        }

        [HttpGet("GetById/{id:int}")]
        public async Task<ActionResult<ApiResponse<ProductDto>>> GetById(int id)
        {
           
            var response = await productService.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpPost("Add")]
        [Authorize(Roles ="Admin")]
        public async Task<ActionResult<ApiResponse<ProductDto>>> Add([FromBody] ProductDto newProduct)
        {
            var response = await productService.AddAsync(newProduct);
            return Ok(response);
        }
        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<ProductDto>>> Delete(int id)
        {
            var response = await productService.DeleteAsync(id);
            return Ok(response);
        }
        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<ProductDto>>> Update(int id,[FromBody] ProductDto updatedProduct)
        {
            if (updatedProduct.Id != 0 && updatedProduct.Id != id)
            {
                return BadRequest("The ID in the URL does not match the ID in the request body.");
            }

            updatedProduct.Id = id;

            var response = await productService.UpdateAsync(updatedProduct);
            if (response == null) return NotFound($"Product with ID {id} not found.");
            return Ok(response);
        }
    }
}
