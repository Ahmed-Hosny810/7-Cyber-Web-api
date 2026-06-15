using ECommerce.Application.Interfaces.Repository;
using ECommerce.Domain.Models;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repositories
{
    public class OrderRepositoryAsync : GenericRepositoryAsync<Order, int>, IOrderRepository
    {
        private readonly ApplicationDbContext context;
        private readonly DbSet<Order> _dbSet;

        public OrderRepositoryAsync(ApplicationDbContext _context) : base(_context)
        {
            context = _context;
            _dbSet = context.Set<Order>();
        }

        public async Task<IReadOnlyList<Order>> GetPagedOrdersWithDetailsAsync(int pageNumber, int pageSize, params Expression<Func<Order, object>>[] includes)
        {
            IQueryable<Order> query = _dbSet;
            if (includes != null && includes.Length>0)
            {
                foreach (var entity in includes)
                {
                    query = query.Include(entity);
                }
            }
            query = query.OrderByDescending(o => o.OrderDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);
            return await query.ToListAsync();
        }

        public async Task<Order> GetOrderByIdAsync(int orderId)
        {
            return await _dbSet
             .Include(o => o.Items)
            .Include(o => o.ShippingAddress)
            .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        public async Task<Order> GetOrderByUserIdAsync(string userId, params Expression<Func<Order, object>>[] includes)
        {
            IQueryable<Order> query = _dbSet;
            if (includes != null && includes.Length > 0)
            {
                foreach (var entity in includes)
                {
                    query = query.Include(entity);
                }
            }
            return await query.FirstOrDefaultAsync(query => query.UserId == userId);

        }

        
    }
}
