using ECommerce.Application.Dtos;
using ECommerce.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interfaces.Service
{
    public interface ICartItemServiceAsync
    {
       Task<PagedApiResponse<List<CartItemDto>>> GetPagedReponseAsync(int pageNumber, int pageSize);
       Task<List<CartItemDto>> GetAllAsync(int pageNumber, int pageSize);
        Task<ApiResponse<CartItemDto>> GetByIdAsync(int id);
        Task<ApiResponse<CartItemDto>> AddAsync(CartItemDto cartItemDto);
        Task<ApiResponse<CartItemDto>> UpdateAsync(CartItemDto updatedCartItem);
        Task<ApiResponse<CartItemDto>> DeleteAsync(int id);
    }
}
