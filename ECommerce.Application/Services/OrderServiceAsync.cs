using AutoMapper;
using ECommerce.Application.Dtos;
using ECommerce.Application.Features.Order;
using ECommerce.Application.Interfaces.Service;
using ECommerce.Application.UnitOfWork;
using ECommerce.Application.Wrappers;
using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class OrderServiceAsync : IOrderServiceAsync
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IProductServiceAsync productService;

        public OrderServiceAsync(IUnitOfWork _unitOfWork,IMapper _mapper, IProductServiceAsync _productService)
        {
            unitOfWork = _unitOfWork;
            mapper = _mapper;
            productService = _productService;
        }
        public async Task<PagedApiResponse<List<OrderDto>>> GetPagedReponseWithDetailsAsync(int pageNumber, int pageSize, OrderIncludes includes)
        {
            try
            {
                var includeExpressions = new List<Expression<Func<Order, object>>>();
                if (includes?.OrderItems==true)
                {
                    includeExpressions.Add(o => o.Items);
                }
                if (includes?.ShippingAddress == true)
                {
                    includeExpressions.Add(o => o.ShippingAddress);
                }

                var itemsCount = await unitOfWork.Order.GetTotalCountAsync();
                var orders = await unitOfWork.Order.GetPagedOrdersWithDetailsAsync(pageNumber, pageSize, includeExpressions.ToArray());
                var ordersDto = mapper.Map<List<OrderDto>>(orders);
                return new PagedApiResponse<List<OrderDto>>(
                data: ordersDto,
                pageNumber: pageNumber,
                pageSize: pageSize,
                totalCount: itemsCount
                  );
            }
            catch (Exception ex)
            {
                var emptyList = new List<OrderDto>();
                return new PagedApiResponse<List<OrderDto>>(
                    data: emptyList,
                    pageNumber: pageNumber,
                    pageSize: pageSize,
                    totalCount: 0
                );
            }
        }
        
        public async Task<ApiResponse<OrderDto>> GetByIdAsync(int id)
        {
            try
            {
                var order = await unitOfWork.Order.GetOrderByIdAsync(id);
                var orderDto = mapper.Map<OrderDto>(order);
                return new ApiResponse<OrderDto>(data: orderDto);
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderDto>(message: "An unexpected error occurred while retreving your order");
            }
        }

        public async Task<ApiResponse<OrderDto>> GetByUserIdAsync(string userId, OrderIncludes includes)
        {
            try
            {
                var includeExpressions = new List<Expression<Func<Order, object>>>();
                if (includes?.OrderItems == true)
                {
                    includeExpressions.Add(o => o.Items);
                }
                if (includes?.ShippingAddress == true)
                {
                    includeExpressions.Add(o => o.ShippingAddress);
                }
                var order = await unitOfWork.Order.GetOrderByUserIdAsync(userId, includeExpressions.ToArray());
                var orderDto = mapper.Map<OrderDto>(order);
                return new ApiResponse<OrderDto>(data: orderDto);
            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderDto>(message: "An unexpected error occurred while retreving your order");
            }
        }
        public async Task<ApiResponse<OrderDto>> AddAsync(OrderDto orderDto)
        {
            try
            {
                if (orderDto == null)
                    return new ApiResponse<OrderDto>("Unable to submit your order!!");

                await unitOfWork.BeginTransactionAsync();

                var order = mapper.Map<Order>(orderDto);
                await unitOfWork.Order.AddAsync(order);

                foreach (var item in order.Items)
                {
                    await productService.UpdateStockQuantityAsync(item.ProductId, -item.Quantity);
                }

                await unitOfWork.SaveAsync();
                await unitOfWork.CommitAsync();

                var savedOrderDto = mapper.Map<OrderDto>(order);
                return new ApiResponse<OrderDto>(data: savedOrderDto);
            }
            catch (Exception)
            {
                await unitOfWork.RollbackAsync();
                return new ApiResponse<OrderDto>(message: "An unexpected error occurred while submitting your order ");
            }
        }

        public async Task<ApiResponse<OrderDto>> DeleteAsync(int id)
        {
            try
            {
                var order = await unitOfWork.Order.GetByIdAsync(id);
                if (order != null)
                {
                    await unitOfWork.Order.DeleteAsync(id);
                    await unitOfWork.SaveAsync();
                    return new ApiResponse<OrderDto>(data: null);
                }
                else
                    return new ApiResponse<OrderDto>(message: "Unable to delete the your order!!");

            }
            catch (Exception ex)
            {
                return new ApiResponse<OrderDto>(message: "An unexpected error occurred while deleting your order");
            }
        }

        public async Task<ApiResponse<OrderDto>> UpdateAsync(OrderDto updatedOrder)
        {
            try
            {
                var dbOrder = await unitOfWork.Order.GetOrderByIdAsync(updatedOrder.Id);
                if (dbOrder != null)
                {
                    mapper.Map(updatedOrder, dbOrder);
                    await unitOfWork.Order.UpdateAsync(dbOrder);
                    await unitOfWork.SaveAsync();
                    return new ApiResponse<OrderDto>( data: updatedOrder);
                }
                else
                    return new ApiResponse<OrderDto>(message: "Order not found");
            }
            catch (Exception err)
            {
                return new ApiResponse<OrderDto>(message: $"An unexpected error occurred while updating Order {err.Message}");
            }
        }
        public async Task<List<OrderDto>> GetAllAsync()
        {
            try
            {
                var orders = await unitOfWork.Order.GetAllAsync();
                var ordersDto = mapper.Map<List<OrderDto>>(orders);
                return ordersDto;
            }
            catch (Exception ex)
            {
                var emptyList = new List<OrderDto>();
                return emptyList;

            }
        }

        #region oldVersion
        //public async Task<PagedApiResponse<List<OrderDto>>> GetPagedReponseAsync(int pageNumber, int pageSize)
        //{
        //    try
        //    {
        //        var orders = await unitOfWork.Order.GetPagedReponseAsync(pageNumber, pageSize);
        //        var ordersDto = mapper.Map<List<OrderDto>>(orders);
        //        var itemsCount = ordersDto.Count();
        //        return new PagedApiResponse<List<OrderDto>>(
        //        data: ordersDto,
        //        pageNumber: pageNumber,
        //        pageSize: pageSize,
        //        totalCount: itemsCount
        //          );
        //    }
        //    catch (Exception ex)
        //    {
        //        var emptyList = new List<OrderDto>();
        //        return new PagedApiResponse<List<OrderDto>>(
        //            data: emptyList,
        //            pageNumber: pageNumber,
        //            pageSize: pageSize,
        //            totalCount: 0
        //        );
        //    }
        //} 
        #endregion
    }
}
