using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interfaces.Repository
{
    public interface IGenericRepositoryAsync<T, TKey> where T : class
    {
        Task<IReadOnlyList<T>> GetPagedReponseAsync(int page = 1, int pageSize = 10);
        Task<IReadOnlyList<T>> GetAllAsync();
        Task<T> GetByIdAsync(TKey id);
        Task<T> AddAsync(T entity);
        Task<int> GetTotalCountAsync();
        Task UpdateAsync(T entity);
        Task DeleteAsync(TKey id);
    }
}
