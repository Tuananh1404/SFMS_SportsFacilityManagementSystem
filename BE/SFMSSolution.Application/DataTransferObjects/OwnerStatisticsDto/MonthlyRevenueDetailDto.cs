using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.DataTransferObjects.OwnerStatisticsDto
{
    public class MonthlyRevenueDetailDto
    {
        public Guid BookingId { get; set; }
        public Guid SlotId { get; set; }
        public string FacilityName { get; set; } = string.Empty;
        public DateTime BookingDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public decimal Price { get; set; }
        public string Status { get; set; } = string.Empty;
        
    }
}
