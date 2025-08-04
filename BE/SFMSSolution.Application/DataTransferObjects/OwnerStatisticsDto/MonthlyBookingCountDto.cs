using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.DataTransferObjects.OwnerStatisticsDto
{
    public class MonthlyBookingCountDto
    {
        public string FacilityName { get; set; } = string.Empty;
        public int BookingCount { get; set; }
    }
}
