using ECommerce.Application.Interfaces.Repository;
using ECommerce.Domain.Models;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repositories
{
    public class OrderItemRepositoryAsync : GenericRepositoryAsync<OrderItem, int>, IOrderItemRepository
    {
        private readonly ApplicationDbContext context;
        private readonly DbSet<OrderItem> _dbSet;
        public OrderItemRepositoryAsync(ApplicationDbContext _context) : base(_context)
        {
            context = _context;
            _dbSet = _context.Set<OrderItem>();
        }
        public async Task<List<OrderItem>> GetAllByOrderIdAsync(int orderId)
        {
            return await _dbSet
                 .Where(oi => oi.OrderId == orderId)
                 .Include(oi => oi.Product)
                 .ToListAsync();
        }

        public async Task<OrderItem?> GetByOrderAndProductAsync(int orderId, int productId)
        {
            return await _dbSet
                .Include(oi => oi.Product)
                .FirstOrDefaultAsync(oi => oi.OrderId == orderId && oi.ProductId == productId);
        }
        public async Task DeleteByOrderAndProductAsync(int orderId, int productId)
        {
            var item = await GetByOrderAndProductAsync(orderId, productId);
            if (item != null)
            {
                _dbSet.Remove(item);
            }
        }


    }
}
