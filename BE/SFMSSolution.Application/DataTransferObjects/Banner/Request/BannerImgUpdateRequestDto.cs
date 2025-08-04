using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.DataTransferObjects.Banner.Request
{
    public class BannerImgUpdateRequestDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}
