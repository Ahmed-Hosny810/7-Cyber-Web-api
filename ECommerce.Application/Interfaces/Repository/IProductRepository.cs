using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interfaces.Repository
{
    public interface IProductRepository: IGenericRepositoryAsync<Product,int>
    {
        Task<List<Product>> GetProductsByCategoryNameAsync(string categoryName, int page , int pageSize );
        Task<List<Product>> GetNewAddedProductsAsync(int page, int pageSize);
    }
}
