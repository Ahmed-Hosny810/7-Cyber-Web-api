using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interfaces.Repository
{
    public interface IOrderRepository: IGenericRepositoryAsync<Order,int>
    {
        Task<IReadOnlyList<Order>> GetPagedOrdersWithDetailsAsync(int pageNumber, int pageSize, params Expression<Func<Order, object>>[] includes);
        Task<Order> GetOrderByIdAsync(int orderId);
        Task<Order> GetOrderByUserIdAsync(string userId, params Expression<Func<Order, object>>[] includes);
    }
}
