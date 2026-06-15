using ECommerce.Application.Dtos;
using ECommerce.Application.Wrappers;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interfaces.Service
{
    public interface IOrderItemServiceAsync
    {
        Task<ApiResponse<List<OrderItemDto>>> GetItemsByOrderIdAsync(int orderId);

        // ✅ Delete a specific product from an order
        Task<ApiResponse<OrderItemDto>> DeleteItemAsync(int orderId, int productId);

        //generic actions
        Task<PagedApiResponse<List<OrderItemDto>>> GetPagedReponseAsync(int pageNumber, int pageSize);
        Task<List<OrderItemDto>> GetAllAsync();
        Task<ApiResponse<OrderItemDto>> GetByIdAsync(int id);
        Task<ApiResponse<OrderItemDto>> AddAsync(OrderItemDto OrderItemDto);
        Task<ApiResponse<OrderItemDto>> UpdateAsync(OrderItemDto updatedOrderItem);
       // Task<ApiResponse<OrderItemDto>> DeleteAsync(int id);
    }
}
