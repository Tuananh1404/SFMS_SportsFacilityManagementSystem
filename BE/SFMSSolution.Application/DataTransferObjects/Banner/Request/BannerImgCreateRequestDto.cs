using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.DataTransferObjects.Banner.Request
{
    public class BannerImgCreateRequestDto
    {
        public string ImageUrl { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
