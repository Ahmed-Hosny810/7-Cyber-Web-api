using ECommerce.Application.Dtos;
using ECommerce.Application.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interfaces.Service
{
    public interface IProductServiceAsync
    {
        Task<PagedApiResponse<List<ProductDto>>> GetPagedReponseAsync(int pageNumber, int pageSize);
        Task<PagedApiResponse<List<ProductDto>>> GetNewAddedProductsAsync(int pageNumber, int pageSize);
        Task<List<ProductDto>> GetAllAsync();
        Task<PagedApiResponse<List<ProductDto>>> GetProductsByCategoryNameAsync(string categoryName, int pageNumber, int pageSize);
        Task<ApiResponse<ProductDto>> GetByIdAsync(int id);
        Task<ApiResponse<ProductDto>> AddAsync(ProductDto productDto);
        Task<ApiResponse<ProductDto>> UpdateAsync(ProductDto updatedProduct);
        Task UpdateStockQuantityAsync(int productId,int quantityChange);
        Task<ApiResponse<ProductDto>> DeleteAsync(int id);
    }
}
