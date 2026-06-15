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
    public class OrderItemServiceAsync : IOrderItemServiceAsync
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;

        public OrderItemServiceAsync(IUnitOfWork _unitOfWork,IMapper _mapper)
        {
            unitOfWork = _unitOfWork;
            mapper = _mapper;
        }

        public async Task<ApiResponse<List<OrderItemDto>>> GetItemsByOrderIdAsync(int orderId)
        {
            var items = await unitOfWork.OrderItem.GetAllByOrderIdAsync(orderId);
            var dto = mapper.Map<List<OrderItemDto>>(items);

            return new ApiResponse<List<OrderItemDto>>(data: dto);
        }

        public async Task<ApiResponse<OrderItemDto>> DeleteItemAsync(int orderId, int productId)
        {
            await unitOfWork.OrderItem.DeleteByOrderAndProductAsync(orderId, productId);
            await unitOfWork.SaveAsync();
            return new ApiResponse<OrderItemDto>(data: null);
        }

        public async Task<ApiResponse<OrderItemDto>> UpdateAsync(OrderItemDto updatedOrderItem)
        {
            try
            {
                var dbOrderItem = await unitOfWork.OrderItem.GetByOrderAndProductAsync(updatedOrderItem.OrderId, updatedOrderItem.ProductId);
                if (dbOrderItem != null)
                {
                    mapper.Map(updatedOrderItem, dbOrderItem);
                    await unitOfWork.OrderItem.UpdateAsync(dbOrderItem);
                    await unitOfWork.SaveAsync();
                    return new ApiResponse<OrderItemDto>(data: updatedOrderItem);
                }
                else
                    return new ApiResponse<OrderItemDto>(message: "Item not found");
            }
            catch (Exception)
            {
                return new ApiResponse<OrderItemDto>(message: "An unexpected error occurred while updating Item");
            }
        }
        //generic functions works on entity id
        public async Task<PagedApiResponse<List<OrderItemDto>>> GetPagedReponseAsync(int pageNumber, int pageSize)
        {
            try
            {
                var orderItems = await unitOfWork.OrderItem.GetPagedReponseAsync(pageNumber, pageSize);
                var orderItemsDto = mapper.Map<List<OrderItemDto>>(orderItems);
                var itemsCount = await unitOfWork.OrderItem.GetTotalCountAsync();
                return new PagedApiResponse<List<OrderItemDto>>(
                data: orderItemsDto,
                pageNumber: pageNumber,
                pageSize: pageSize,
                totalCount: itemsCount
                  );
            }
            catch (Exception ex)
            {
                var emptyList = new List<OrderItemDto>();
                return new PagedApiResponse<List<OrderItemDto>>(
                    data: emptyList,
                    pageNumber: pageNumber,
                    pageSize: pageSize,
                    totalCount: 0
                );
            }
        }
        public async Task<ApiResponse<OrderItemDto>> GetByIdAsync(int id)
        {
            try
            {
                var orderItem = await unitOfWork.OrderItem.GetByIdAsync(id);
                bool found = orderItem != null;
                var orderItemDto = mapper.Map<OrderItemDto>(orderItem);
               // string apiMessage = found ? "Order item retrieved Successfully!!" : "No item found";
                return new ApiResponse<OrderItemDto>( data: orderItemDto);
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderItemDto>(message: "An unexpected error occurred while retreving your item");
            }
        }
        //TO Be deleted
        public async Task<ApiResponse<OrderItemDto>> AddAsync(OrderItemDto OrderItemDto)
        {
            try
            {
                if (OrderItemDto != null)
                {
                    var orderItem = mapper.Map<OrderItem>(OrderItemDto);
                    await unitOfWork.OrderItem.AddAsync(orderItem);
                    await unitOfWork.SaveAsync();
                    var savedOrderItemDto = mapper.Map<OrderItemDto>(orderItem);
                    return new ApiResponse<OrderItemDto>(data: savedOrderItemDto);
                }
                else
                    return new ApiResponse<OrderItemDto>(message: "Unable to add your item!!");
            }
            catch (Exception)
            {
                return new ApiResponse<OrderItemDto>(message: "An unexpected error occurred while adding your item ");
            }
        }

     //   public async Task<ApiResponse<OrderItemDto>> DeleteAsync(int id)
     //   {
     //       try
     //       {
     //           var orderItem = await unitOfWork.OrderItem.GetByIdAsync(id);
     //           if (orderItem != null)
     //           {
     //               await unitOfWork.OrderItem.DeleteAsync(id);
     //               await unitOfWork.SaveAsync();
     //               return new ApiResponse<OrderItemDto>(data: null);
     //           }
     //           else
     //               return new ApiResponse<OrderItemDto>(message: "Unable to delete the your item!!");

     //       }
     //       catch (Exception ex)
     //       {
     //           return new ApiResponse<OrderItemDto>(message: "An unexpected error occurred while deleting your item");
     //       }
     //   }

     
        public async Task<List<OrderItemDto>> GetAllAsync()
        {
            try
            {
                var orderItems = await unitOfWork.OrderItem.GetAllAsync();
                var orderItemsDto = mapper.Map<List<OrderItemDto>>(orderItems);
                return orderItemsDto;
            }
            catch (Exception ex)
            {
                var emptyList = new List<OrderItemDto>();
                return emptyList;

            }
        }

        
    }
}
