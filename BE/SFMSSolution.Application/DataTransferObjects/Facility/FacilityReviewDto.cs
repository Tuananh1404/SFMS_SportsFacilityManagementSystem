using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.DataTransferObjects.Facility
{
    public class FacilityReviewDto
    {
        public Guid Id { get; set; }
        public Guid BookingId { get; set; }
        public Guid FacilityId { get; set; }
        public Guid UserId { get; set; }

        public string? Comment { get; set; }
        public int Rating { get; set; }

        public DateTime CreatedDate { get; set; }

        public string? UserName { get; set; }
        public string FacilityName { get; set; } = string.Empty;
        
    }
}
