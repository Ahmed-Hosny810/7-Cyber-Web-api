using AutoMapper;
using ECommerce.Application.Dtos;
using ECommerce.Application.Interfaces.Service;
using ECommerce.Application.UnitOfWork;
using ECommerce.Application.Wrappers;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class CartItemServiceAsync : ICartItemServiceAsync
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public CartItemServiceAsync(IUnitOfWork _unitOfWork, IMapper _mapper)
        {
            unitOfWork = _unitOfWork;
            mapper = _mapper;
        }
        public async Task<PagedApiResponse<List<CartItemDto>>> GetPagedReponseAsync(int pageNumber, int pageSize)
        {
            try
            {
                var cartItems = await unitOfWork.CartItem.GetPagedReponseAsync(pageNumber, pageSize);
                var cartItemsDto = mapper.Map<List<CartItemDto>>(cartItems);
                var itemsCount = await unitOfWork.CartItem.GetTotalCountAsync();
                return new PagedApiResponse<List<CartItemDto>>(
                data: cartItemsDto,
                pageNumber: pageNumber,
                pageSize: pageSize,
                totalCount: itemsCount
                  );
            }
            catch (Exception ex)
            {
                var emptyList = new List<CartItemDto>();
                return new PagedApiResponse<List<CartItemDto>>(
                    data: emptyList,
                    pageNumber: pageNumber,
                    pageSize: pageSize,
                    totalCount: 0
                );
            }
        }
        public async Task<ApiResponse<CartItemDto>> GetByIdAsync(int id)
        {
           
            try
            {
                var cartItem = await unitOfWork.CartItem.GetByIdAsync(id);
                bool found = cartItem != null;
                var cartItemDto = mapper.Map<CartItemDto>(cartItem);
                //string apiMessage = found ? "Cart item retrieved Successfully!!" : "No item found";
                return new ApiResponse<CartItemDto>(data: cartItemDto);
            }
            catch (Exception ex)
            {
                return new ApiResponse<CartItemDto>(message: "An unexpected error occurred while retreving your item");
            }
        }
        public async Task<ApiResponse<CartItemDto>> AddAsync(CartItemDto cartItemDto)
        {
            try
            {

                if (cartItemDto != null)
                {
                    var cartItem = mapper.Map<CartItem>(cartItemDto);
                    await unitOfWork.CartItem.AddAsync(cartItem);
                    await unitOfWork.SaveAsync();
                    var savedOrderItemDto = mapper.Map<CartItemDto>(cartItem);
                    return new ApiResponse<CartItemDto>(data: savedOrderItemDto);
                }
                else
                    return new ApiResponse<CartItemDto>(message: "Unable to add your item!!");
            }
            catch (Exception)
            {
                return new ApiResponse<CartItemDto>(message: "An unexpected error occurred while adding your item ");
            }
        }

        public async Task<ApiResponse<CartItemDto>> DeleteAsync(int id)
        {
            try
            {
                var cartItem = await unitOfWork.CartItem.GetByIdAsync(id);
                if (cartItem != null)
                {
                    await unitOfWork.CartItem.DeleteAsync(id);
                    await unitOfWork.SaveAsync();
                    return new ApiResponse<CartItemDto>( data: null);
                }
                else
                    return new ApiResponse<CartItemDto>(message: "Unable to delete the your item!!");

            }
            catch (Exception ex)
            {
                return new ApiResponse<CartItemDto>(message: "An unexpected error occurred while deleting your item");
            }
        }


        public async Task<ApiResponse<CartItemDto>> UpdateAsync(CartItemDto updatedCartItem)
        {
            try
            {
                var dbCartItem = await unitOfWork.CartItem.GetByIdAsync(updatedCartItem.Id);
                if (dbCartItem != null)
                {
                    mapper.Map(updatedCartItem, dbCartItem);
                    await unitOfWork.CartItem.UpdateAsync(dbCartItem);
                    await unitOfWork.SaveAsync();
                    return new ApiResponse<CartItemDto>(data: updatedCartItem);
                }
                else
                    return new ApiResponse<CartItemDto>(message: "Item not found");
            }
            catch (Exception)
            {
                return new ApiResponse<CartItemDto>(message: "An unexpected error occurred while updating Item");
            }
        }
        public async Task<List<CartItemDto>> GetAllAsync(int pageNumber, int pageSize)
        {
            try
            {
                var cartItems = await unitOfWork.CartItem.GetAllAsync();
                var cartItemsDto = mapper.Map<List<CartItemDto>>(cartItems);
                return cartItemsDto;
            }
            catch (Exception ex)
            {
                var emptyList = new List<CartItemDto>();
                return emptyList;

            }
        }
    }
}
