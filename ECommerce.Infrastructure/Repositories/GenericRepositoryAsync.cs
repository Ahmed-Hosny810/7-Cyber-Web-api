using ECommerce.Application.Interfaces.Repository;
using ECommerce.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.Repositories
{
    public class GenericRepositoryAsync<T, Tkey> : IGenericRepositoryAsync<T, Tkey> where T : class
    {
        private readonly ApplicationDbContext context;
        private readonly DbSet<T> _dbSet;
        public GenericRepositoryAsync(ApplicationDbContext _context)
        {
            context = _context;
            _dbSet = context.Set<T>();

        }
        public virtual async Task<IReadOnlyList<T>> GetPagedReponseAsync(int page = 1, int pageSize = 10)
        {
            
           return await _dbSet.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(); 
        }
        public virtual async Task<IReadOnlyList<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public virtual async Task<T> GetByIdAsync(Tkey id)
        {
            return await _dbSet.FindAsync(id);
        }
        public virtual async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            return entity ;
        }

        public virtual async Task DeleteAsync(Tkey id)
        {
            var entity = await GetByIdAsync(id);
            if (entity != null)
            {
                _dbSet.Remove(entity);
            }
        }


        public virtual Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            return Task.CompletedTask;
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _dbSet.CountAsync();
        }
    }
}
