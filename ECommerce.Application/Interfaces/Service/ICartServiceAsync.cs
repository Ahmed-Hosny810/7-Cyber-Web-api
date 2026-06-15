using ECommerce.Application.Dtos;
using ECommerce.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interfaces.Service
{
    public interface ICartServiceAsync
    {
        Task<PagedApiResponse<List<CartDto>>> GetPagedReponseAsync(int pageNumber, int pageSize);
        Task<List<CartDto>> GetAllAsync();
        Task<ApiResponse<CartDto>> GetByIdAsync(int id);
        Task<ApiResponse<CartDto>> GetByUserIdAsync(string id);
        Task<ApiResponse<CartDto>> AddAsync(CartDto cartDto);
        Task<ApiResponse<CartDto>> UpdateAsync(CartDto updatedCart);
        Task<ApiResponse<CartDto>> DeleteAsync(int id);
    }
}
