using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interfaces.Repository
{
    public interface IOrderItemRepository: IGenericRepositoryAsync<OrderItem,int>
    {
        Task<List<OrderItem>> GetAllByOrderIdAsync(int orderId);

        Task<OrderItem?> GetByOrderAndProductAsync(int orderId, int productId);

        Task DeleteByOrderAndProductAsync(int orderId, int productId);
    }
}
