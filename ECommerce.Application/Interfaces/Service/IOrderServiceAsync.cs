using ECommerce.Application.Dtos;
using ECommerce.Application.Features.Order;
using ECommerce.Application.Wrappers;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interfaces.Service
{
    public interface IOrderServiceAsync
    {
       // Task<PagedApiResponse<List<OrderDto>>> GetPagedReponseAsync(int pageNumber, int pageSize);
        Task<PagedApiResponse<List<OrderDto>>> GetPagedReponseWithDetailsAsync(int pageNumber, int pageSize, OrderIncludes includes);
        Task<List<OrderDto>> GetAllAsync();
        Task<ApiResponse<OrderDto>> GetByIdAsync(int id);
        Task<ApiResponse<OrderDto>> GetByUserIdAsync(string userId, OrderIncludes includes);
        Task<ApiResponse<OrderDto>> AddAsync(OrderDto orderDto);
        Task<ApiResponse<OrderDto>> UpdateAsync(OrderDto updatedOrder);
        Task<ApiResponse<OrderDto>> DeleteAsync(int id);
    }
}
