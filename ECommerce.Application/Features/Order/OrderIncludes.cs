using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Features.Order
{
    public class OrderIncludes
    {
        [DefaultValue(false)]
        public bool OrderItems { get; set; }
        [DefaultValue(false)]
        public bool ShippingAddress { get; set; }
    }
}
