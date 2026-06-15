using ECommerce.Application.Dtos;
using ECommerce.Domain.Models;
using ECommerce.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interfaces.Service
{
    public interface ICategoryServiceAsync
    {
        Task<PagedApiResponse<List<CategoryDto>>> GetPagedReponseAsync(int pageNumber, int pageSize);
        Task<List<CategoryDto>> GetAllAsync();
        Task<ApiResponse<CategoryDto>> GetByIdAsync(int id);
        Task<ApiResponse<CategoryDto>> AddAsync(CategoryDto categoryDto);
        Task<ApiResponse<CategoryDto>> UpdateAsync(CategoryDto updatedCategory);
        Task<ApiResponse<CategoryDto>> DeleteAsync(int id);
    }
}
