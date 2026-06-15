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
    public class ProductRepositoryAsync : GenericRepositoryAsync<Product, int>, IProductRepository
    {
        private readonly ApplicationDbContext context;
        private readonly DbSet<Product> _dbSet;
        public ProductRepositoryAsync(ApplicationDbContext _context) : base(_context)
        {
            context = _context;
            _dbSet = context.Set<Product>();
        }

        public async Task<List<Product>> GetNewAddedProductsAsync(int page = 1, int pageSize = 10)
        {
            return await _dbSet.Skip((page - 1) * pageSize).Take(pageSize).OrderByDescending(p=>p.CreatedAt).ToListAsync();
        }

        public async Task<List<Product>> GetProductsByCategoryNameAsync(string categoryName, int page = 1, int pageSize = 10)
        {
           return await _dbSet.Where(p=>p.Category.Name.ToLower().Trim() == categoryName.ToLower().Trim())
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

       
    }
}
