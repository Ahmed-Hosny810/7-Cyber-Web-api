using AutoMapper;
using ECommerce.Application.Dtos;
using ECommerce.Application.Interfaces.Service;
using ECommerce.Application.UnitOfWork;
using ECommerce.Application.Wrappers;
using ECommerce.Domain.Models;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class ProductServiceAsync : IProductServiceAsync
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly FileUploadSettings fileUploadSettings;

        public ProductServiceAsync(IUnitOfWork _unitOfWork, IMapper _mapper, IOptions<FileUploadSettings> _fileUploadSettings)
        {
            unitOfWork = _unitOfWork;
            mapper = _mapper;
            fileUploadSettings = _fileUploadSettings.Value;
        }
        

        public async Task<PagedApiResponse<List<ProductDto>>> GetPagedReponseAsync(int pageNumber, int pageSize)
        {
            try
            {
                var products = await unitOfWork.Product.GetPagedReponseAsync(pageNumber, pageSize);
                var productsDto = mapper.Map<List<ProductDto>>(products);
                var itemsCount = await unitOfWork.Product.GetTotalCountAsync();
                foreach (var productDto in productsDto)
                {
                    if (!string.IsNullOrEmpty(productDto.ImageUrl))
                    {
                        productDto.ImageUrl = BuildImageUrl(productDto.ImageUrl);
                    }
                }
                return new PagedApiResponse<List<ProductDto>>(
                data: productsDto,
                pageNumber: pageNumber,
                pageSize: pageSize,
                totalCount: itemsCount
                  );
            }
            catch (Exception ex)
            {
                var emptyList = new List<ProductDto>();
                return new PagedApiResponse<List<ProductDto>>(
                    data: emptyList,
                    pageNumber: pageNumber,
                    pageSize: pageSize,
                    totalCount: 0
                );

            }
            
        }
        public async Task<ApiResponse<ProductDto>> GetByIdAsync(int id)
        {
            try
            {
                var product = await unitOfWork.Product.GetByIdAsync(id);
                bool found = product != null;
                var productDto = mapper.Map<ProductDto>(product);
                if ( !string.IsNullOrEmpty(productDto.ImageUrl))
                {
                    productDto.ImageUrl = BuildImageUrl(productDto.ImageUrl);
                }
                return new ApiResponse<ProductDto>( data: productDto);
            }
            catch (Exception ex)
            {
                return new ApiResponse<ProductDto>(message: "An unexpected error occurred while retreving Product");
            }
        }
        public async Task<ApiResponse<ProductDto>> AddAsync(ProductDto productDto)
        {
            try
            {
                if (productDto == null)
                    return new ApiResponse<ProductDto>(message: "Product data is required");

                if (!string.IsNullOrEmpty(productDto.ImageUrl))
                {
                    productDto.ImageUrl = await SaveProductImageAsync(productDto.ImageUrl) ??"";
                }
                    var product=mapper.Map<Product>(productDto);
                    await unitOfWork.Product.AddAsync(product);
                    await unitOfWork.SaveAsync();
                    var savedProductDto = mapper.Map<ProductDto>(product);
                    return new ApiResponse<ProductDto>(data: savedProductDto);
            }
            catch (Exception)
            {
                return new ApiResponse<ProductDto>(message: "An unexpected error occurred while adding Product ");
            } 
        }

        public async Task<ApiResponse<ProductDto>> DeleteAsync(int id)
        {
            try
            {
                var product= await unitOfWork.Product.GetByIdAsync(id);
                if (product!=null)
                {
                   await unitOfWork.Product.DeleteAsync(id);
                    await unitOfWork.SaveAsync();
                    return new ApiResponse<ProductDto>( data: null);
                }
                else
                    return new ApiResponse<ProductDto>(message: "Can not delete the product");

            }
            catch (Exception ex)
            {
                return new ApiResponse<ProductDto>(message: "An unexpected error occurred while deleting Product");
            }
        }

        public async Task<ApiResponse<ProductDto>> UpdateAsync(ProductDto updatedProduct)
        {
            try
            {
                if (updatedProduct == null)
                    return new ApiResponse<ProductDto>(message: "Product data is required.");


                var dbProduct = await unitOfWork.Product.GetByIdAsync(updatedProduct.Id);
                if (dbProduct == null)
                    return new ApiResponse<ProductDto>(message: "Product not found.");

                if (!string.IsNullOrEmpty(updatedProduct.ImageUrl))
                {
                    // Case 1: If client sent a full URL
                    if (updatedProduct.ImageUrl.StartsWith(fileUploadSettings.BaseUrl, StringComparison.OrdinalIgnoreCase))
                    {
                        // Extract only the filename from the URL
                        updatedProduct.ImageUrl=Path.GetFileName(updatedProduct.ImageUrl);

                    }
                    // Case 2: If it's a Base64 image
                    else
                    {
                        updatedProduct.ImageUrl = await SaveProductImageAsync(updatedProduct.ImageUrl)??"";
                        // delete the old picture 
                        DeleteProductImage(dbProduct.ImageUrl);
                    }

                }
                mapper.Map(updatedProduct, dbProduct);
                await unitOfWork.Product.UpdateAsync(dbProduct);
                await unitOfWork.SaveAsync();

                return new ApiResponse<ProductDto>(data: updatedProduct);
            }
            catch (Exception)
            {
                return new ApiResponse<ProductDto>(message: "An unexpected error occurred while updating Product");
            }
        }

        public async Task UpdateStockQuantityAsync(int productId, int quantityChange)
        {
            try
            {
                var product = await unitOfWork.Product.GetByIdAsync(productId);

                if (product == null)
                {
                    throw new Exception($"Product ID {productId} not found during stock update.");
                }

                // Perform Validation (Prevent negative stock)
                if (product.StockQuantity + quantityChange < 0)
                {
                    throw new Exception($"Insufficient stock for product ID {productId}. Available: {product.StockQuantity}.");
                }

                product.StockQuantity += quantityChange;
                await unitOfWork.Product.UpdateAsync(product);

            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to finalize stock update for product ID {productId}.", ex);
            }
        }
        public async Task<List<ProductDto>> GetAllAsync()
        {
            try
            {
                var products = await unitOfWork.Product.GetAllAsync();
                var productsDto = mapper.Map<List<ProductDto>>(products);
                return productsDto;
            }
            catch (Exception ex)
            {
                var emptyList = new List<ProductDto>();
                return emptyList;

            }
        }

        public async Task<PagedApiResponse<List<ProductDto>>> GetProductsByCategoryNameAsync(string categoryName, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var products=await unitOfWork.Product.GetProductsByCategoryNameAsync(categoryName,page: pageNumber, pageSize);
                var productsDto = mapper.Map<List<ProductDto>>(products);
                var itemsCount = productsDto.Count();
                foreach (var productDto in productsDto)
                {
                    if (!string.IsNullOrEmpty(productDto.ImageUrl))
                    {
                        productDto.ImageUrl = BuildImageUrl(productDto.ImageUrl);
                    }
                }
                return new PagedApiResponse<List<ProductDto>>(
                data: productsDto,
                pageNumber: pageNumber,
                pageSize: pageSize,
                totalCount: itemsCount
                  );

            }
            catch (Exception)
            {
                return new PagedApiResponse<List<ProductDto>>(
                   message: "An unexpected error occurred during category filter"
                );
            }
        }

        public async Task<PagedApiResponse<List<ProductDto>>> GetNewAddedProductsAsync(int pageNumber, int pageSize)
        {
            try
            {
                var products = await unitOfWork.Product.GetNewAddedProductsAsync(page: pageNumber, pageSize);
                var productsDto = mapper.Map<List<ProductDto>>(products);
                var itemsCount = await unitOfWork.Product.GetTotalCountAsync();
                foreach (var productDto in productsDto)
                {
                    if (!string.IsNullOrEmpty(productDto.ImageUrl))
                    {
                        productDto.ImageUrl = BuildImageUrl(productDto.ImageUrl);
                    }
                }
                return new PagedApiResponse<List<ProductDto>>(
                data: productsDto,
                pageNumber: pageNumber,
                pageSize: pageSize,
                totalCount: itemsCount
                  );

            }
            catch (Exception)
            {
                return new PagedApiResponse<List<ProductDto>>(
                   message: "An unexpected error occurred while retreving Products"
                );
            }
        }
         // -------------------- Helper Methods----------------------
        private string BuildImageUrl(string fileName)
        {
            var relativePath = fileUploadSettings.ProductImagesPath
                .Replace("wwwroot", "")
                .Replace("\\", "/")
                .Trim('/');

            return $"{fileUploadSettings.BaseUrl.TrimEnd('/')}/{relativePath}/{fileName}";
        }
        private async Task<string?> SaveProductImageAsync(string? imageBase64)
        {
            if (string.IsNullOrEmpty(imageBase64))
                return null;

            try
            {
                // Handle data URL format (e.g. "data:image/jpeg;base64,XXXX")
                string base64String = imageBase64;
                if (base64String.Contains(","))
                {
                    base64String = base64String.Split(',')[1];
                }

                byte[] imageBytes = Convert.FromBase64String(base64String);
                string fileName = $"{Guid.NewGuid()}.jpg";

                // Ensure folder exists
                string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), fileUploadSettings.ProductImagesPath);
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                string filePath = Path.Combine(uploadsFolder, fileName);
                await File.WriteAllBytesAsync(filePath, imageBytes);

                return fileName;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error processing image: {ex.Message}");
            }
        }

        private void DeleteProductImage(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;

            string imagePath = Path.Combine(Directory.GetCurrentDirectory(), fileUploadSettings.ProductImagesPath, fileName);

            if (File.Exists(imagePath))
            {
                try
                {
                    File.Delete(imagePath);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Could not delete image file: {ex.Message}");
                }
            }
        }
    }
}
