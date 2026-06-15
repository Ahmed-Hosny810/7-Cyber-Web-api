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
    public class CartServiceAsync : ICartServiceAsync
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly FileUploadSettings fileUploadSettings;

        public CartServiceAsync(IUnitOfWork _unitOfWork, IMapper _mapper, IOptions<FileUploadSettings> _fileUploadSettings)
        {
            unitOfWork = _unitOfWork;
            mapper = _mapper;
            fileUploadSettings = _fileUploadSettings.Value;
        }
        public async Task<PagedApiResponse<List<CartDto>>> GetPagedReponseAsync(int pageNumber, int pageSize)
        {
            try
            {
                var carts = await unitOfWork.Cart.GetPagedReponseAsync(pageNumber, pageSize);
                var cartsDto = mapper.Map<List<CartDto>>(carts);
                foreach (var cartDto in cartsDto)
                {
                    foreach (var item in cartDto.Items)
                    {
                        if (!string.IsNullOrEmpty(item.Product.ImageUrl))
                        {
                            item.Product.ImageUrl = BuildImageUrl(item.Product.ImageUrl);
                        }
                    }
                }
                var itemsCount = await unitOfWork.Cart.GetTotalCountAsync();
                return new PagedApiResponse<List<CartDto>>(
                data: cartsDto,
                pageNumber: pageNumber,
                pageSize: pageSize,
                totalCount: itemsCount
                  );
            }
            catch (Exception ex)
            {
                var emptyList = new List<CartDto>();
                return new PagedApiResponse<List<CartDto>>(
                    data: emptyList,
                    pageNumber: pageNumber,
                    pageSize: pageSize,
                    totalCount: 0
                );
            }
        }
        public async Task<ApiResponse<CartDto>> GetByIdAsync(int id)
        {
            try
            {
                var cart = await unitOfWork.Cart.GetByIdAsync(id);
                bool found = cart != null;
                var cartDto = mapper.Map<CartDto>(cart);
                foreach (var item in cartDto.Items)
                {
                    if (!string.IsNullOrEmpty(item.Product.ImageUrl))
                    {
                        item.Product.ImageUrl = BuildImageUrl(item.Product.ImageUrl);
                    }
                }
                return new ApiResponse<CartDto>(data: cartDto);
            }
            catch (Exception ex)
            {
                return new ApiResponse<CartDto>(message: "An unexpected error occurred while retreving your cart");
            }
        }
        public async Task<ApiResponse<CartDto>> GetByUserIdAsync(string userId)
        {
            try
            {
                var cart = await unitOfWork.Cart.GetCartByUserIdAsync(userId);
                if (cart ==null)
                {
                    return new ApiResponse<CartDto>(message: "No cart found ");
                }
                var cartDto = mapper.Map<CartDto>(cart);
                    foreach (var item in cartDto.Items)
                    {
                        if (!string.IsNullOrEmpty(item.Product.ImageUrl))
                        {
                            item.Product.ImageUrl = BuildImageUrl(item.Product.ImageUrl);
                        }
                    }
                
                return new ApiResponse<CartDto>(data: cartDto);
            }
            catch (Exception ex)
            {
                return new ApiResponse<CartDto>(message: "An unexpected error occurred while retreving your cart");
            }
        }
        public async Task<ApiResponse<CartDto>> AddAsync(CartDto cartDto)
        {
            try
            {
                if (cartDto != null)
                {
                    var cart = mapper.Map<Cart>(cartDto);
                    await unitOfWork.Cart.AddAsync(cart);
                    await unitOfWork.SaveAsync();
                    var savedCartDto = mapper.Map<CartDto>(cart);
                    return new ApiResponse<CartDto>(data: savedCartDto);
                }
                else
                    return new ApiResponse<CartDto>(message: "Unable to add your cart!!");
            }
            catch (Exception)
            {
                return new ApiResponse<CartDto>(message: "An unexpected error occurred while adding your cart ");
            }
        }

        public async Task<ApiResponse<CartDto>> DeleteAsync(int id)
        {
            try
            {
                var cart = await unitOfWork.Cart.GetByIdAsync(id);
                if (cart != null)
                {
                    await unitOfWork.Cart.DeleteAsync(id);
                    await unitOfWork.SaveAsync();
                    return new ApiResponse<CartDto>( data: null);
                }
                else
                    return new ApiResponse<CartDto>(message: "Unable to delete the your cart!!");

            }
            catch (Exception ex)
            {
                return new ApiResponse<CartDto>(message: "An unexpected error occurred while deleting your cart");
            }
        }


        public async Task<ApiResponse<CartDto>> UpdateAsync(CartDto updatedCart)
        {
            try
            {
                var dbCart = await unitOfWork.Cart.GetByIdAsync(updatedCart.Id);
                if (dbCart != null)
                {
                    mapper.Map(updatedCart, dbCart);
                    await unitOfWork.Cart.UpdateAsync(dbCart);
                    await unitOfWork.SaveAsync();
                    return new ApiResponse<CartDto>( data: updatedCart);
                }
                else
                    return new ApiResponse<CartDto>(message: "Cart not found");
            }
            catch (Exception)
            {
                return new ApiResponse<CartDto>(message: "An unexpected error occurred while updating cart");
            }
        }
        public async Task<List<CartDto>> GetAllAsync()
        {
            try
            {
                var carts = await unitOfWork.Cart.GetAllAsync();
                var cartsDto = mapper.Map<List<CartDto>>(carts);
                return cartsDto;
            }
            catch (Exception ex)
            {
                var emptyList = new List<CartDto>();
                return emptyList;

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

    }
}
