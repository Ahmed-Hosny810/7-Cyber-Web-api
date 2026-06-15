using ECommerce.Application.Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.UnitOfWork
{
    public interface IUnitOfWork:IDisposable
    {
            public IProductRepository Product { get; }
            public IOrderRepository Order { get; }
            public IOrderItemRepository OrderItem { get; }
            public ICartRepository Cart { get; }
            public ICartItemRepository CartItem { get; }
            public ICategoryRepository Category { get; }

            Task<int> SaveAsync();

        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();

    }
}
