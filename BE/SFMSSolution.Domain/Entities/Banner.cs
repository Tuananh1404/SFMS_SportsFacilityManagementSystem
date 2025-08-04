using SFMSSolution.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Domain.Entities
{
    public class Banner : BaseEntity
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Guid OwnerId { get; set; }                // FK đến User
        public User? Owner { get; set; }

        public bool IsActive { get; set; } = true;       // Hiện thị hay không trên trang chủ

        public ICollection<BannerImg> Images { get; set; } = new List<BannerImg>();
    }
}
