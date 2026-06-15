using ECommerce.Application.Interfaces.Repository;
using ECommerce.Domain.Models;
using ECommerce.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repositories
{
    public class CategoryRepositoryAsync : GenericRepositoryAsync<Category, int>, ICategoryRepository
    {
        public CategoryRepositoryAsync(ApplicationDbContext _context) : base(_context)
        {
        }
    }
}
