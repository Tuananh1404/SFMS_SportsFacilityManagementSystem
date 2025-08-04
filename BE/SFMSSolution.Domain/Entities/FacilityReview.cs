using SFMSSolution.Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Domain.Entities
{
    public class FacilityReview : BaseEntity
    {
        public Guid BookingId { get; set; }
        public Guid FacilityId { get; set; }
        public Guid UserId { get; set; }

        public int Rating { get; set; }
        public string? Comment { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation
        public Booking Booking { get; set; } = default!;
        public Facility Facility { get; set; } = default!;
        public User User { get; set; } = default!;
    }

}
