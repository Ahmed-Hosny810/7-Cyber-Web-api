using ECommerce.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Interfaces.Repository
{
    public interface ICartRepository: IGenericRepositoryAsync<Cart,int>
    {
        Task<Cart> GetCartByUserIdAsync(string userId);
    }
}
