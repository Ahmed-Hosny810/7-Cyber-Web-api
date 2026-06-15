using ECommerce.Application.Interfaces.Repository;
using ECommerce.Application.UnitOfWork;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Infrastructure.UnitOfWork
{
    #region Documentation
    /*
* UnitOfWork Pattern (with Lazy Initialization)
* ----------------------------------------------
* This class coordinates multiple repositories and ensures they 
* share the same DbContext during a single request.
*
* Key points:
* - Repositories are created only when first accessed (lazy initialization).
* - All repositories share the same ApplicationDbContext instance.
* - Complete() commits all changes to the database in one transaction.S
* - Dispose() releases the DbContext to free resources.
*
* Why Lazy Initialization?
* - Avoids creating all repository instances up front.
* - Only the repositories actually used in a request are instantiated.
*
* Usage example:
*   using (var uow = new UnitOfWork(context))
*   {
*       var product = uow.Product.GetById(1);
*       uow.Cart.Add(newCart);
*       uow.Complete();  // saves both operations together
*   }
*
* Lifetime:
* - Typically registered as Scoped in DI:
*     builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
*
*/
    #endregion
    public class UnitOfWork : IUnitOfWork
    {

        private readonly ApplicationDbContext context;
        private IDbContextTransaction _transaction;

        // Private backing fields
        private IProductRepository _product;
        private IOrderRepository _order;
        private ICartRepository _cart;
        private ICartItemRepository _cartItem;
        private ICategoryRepository _category;
        private IOrderItemRepository _orderItem;

        public UnitOfWork(ApplicationDbContext _context)
        {
            context = _context;
        }

        // Lazy properties
        public IProductRepository Product
            => _product ??= new ProductRepositoryAsync(context);

        public IOrderRepository Order
            => _order ??= new OrderRepositoryAsync(context);

        public ICartRepository Cart
            => _cart ??= new CartRepositoryAsync(context);

        public ICartItemRepository CartItem
            => _cartItem ??= new CartItemRepositoryAsync(context);

        public ICategoryRepository Category
            => _category ??= new CategoryRepositoryAsync(context);

        public IOrderItemRepository OrderItem
            => _orderItem ??= new OrderItemRepositoryAsync(context);

        public async Task<int> SaveAsync()
        {
            return await context.SaveChangesAsync();
        }

        public void Dispose()
        {
            context.Dispose();
        }

        public async Task BeginTransactionAsync()
        {
            _transaction=await context.Database.BeginTransactionAsync();
        }

        public async Task CommitAsync()
        {
            await _transaction.CommitAsync();
            await _transaction.DisposeAsync();
        }

        public async Task RollbackAsync()
        {
            await _transaction.RollbackAsync();
            await _transaction.DisposeAsync();
        }
    }
}
