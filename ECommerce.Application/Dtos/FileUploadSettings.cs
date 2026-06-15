using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Dtos
{
    public class FileUploadSettings
    {
        public string ProductImagesPath { get; set; }
        public string BaseUrl { get; set; } = string.Empty;

    }
}
