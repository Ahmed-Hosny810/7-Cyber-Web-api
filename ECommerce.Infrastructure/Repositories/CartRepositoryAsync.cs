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
    public class CartRepositoryAsync : GenericRepositoryAsync<Cart, int>, ICartRepository
    {
        private readonly ApplicationDbContext context;
        private readonly DbSet<Cart> _dbSet;
        public CartRepositoryAsync(ApplicationDbContext _context) : base(_context)
        {
            context = _context;
            _dbSet = context.Set<Cart>();
        }

        public async Task<Cart> GetCartByUserIdAsync(string userId)
        {
            return await _dbSet.Include(c => c.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
    }
}
