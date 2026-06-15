using ECommerce.Application.Dtos;
using ECommerce.Application.Interfaces.Service;
using ECommerce.Application.Wrappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ECommerce_CleanArch.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryServiceAsync categoryService;

        public CategoriesController(ICategoryServiceAsync _categoryService)
        {
            categoryService = _categoryService;
        }
        [HttpGet("GetAll/{pageNumber}/{pageSize}")]
        public async Task<ActionResult<PagedApiResponse<IEnumerable<CategoryDto>>>> GetAll(int pageNumber, int pageSize)
        {
            var response = await categoryService.GetPagedReponseAsync(pageNumber, pageSize);
            return Ok(response);
        }

        [HttpGet("GetById{id}")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> GetById(int id)
        {
            var response = await categoryService.GetByIdAsync(id);
            return Ok(response);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> Add([FromBody] CategoryDto newCategory)
        {
            var response = await categoryService.AddAsync(newCategory);
            return Ok(response);
        }
        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> Delete(int id)
        {
            var response = await categoryService.DeleteAsync(id);
            return Ok(response);
        }
        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<ApiResponse<CategoryDto>>> Update(int id,[FromBody] CategoryDto updatedCategory)
        {
            if (updatedCategory.Id != 0 && updatedCategory.Id != id)
            {
                return BadRequest("The ID in the URL does not match the ID in the request body.");
            }

            updatedCategory.Id = id;
            var response = await categoryService.UpdateAsync(updatedCategory);
            return Ok(response);
        }
    }
}
