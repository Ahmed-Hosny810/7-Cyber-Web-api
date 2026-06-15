using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Wrappers
{
    public class PagedApiResponse<T> : ApiResponse<T>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public PagedApiResponse(T data, int pageNumber, int pageSize, int totalCount)
        {
            this.PageNumber = pageNumber;
            this.PageSize = pageSize;
            this.Data = data;
            this.TotalCount = totalCount;
            this.Message = null;
            this.Succeeded = true;
            this.Errors = null;
        }
        public PagedApiResponse(string message):base(message)
        { 
        }
    }
}
