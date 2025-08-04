using SFMSSolution.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Domain.Entities
{
    public class BannerImg : BaseEntity
    {
        [Required]
        public string ImageUrl { get; set; } = string.Empty;

        public string? Description { get; set; }

        public Guid BannerId { get; set; }               // FK
        public Banner? Banner { get; set; }
    }
}
