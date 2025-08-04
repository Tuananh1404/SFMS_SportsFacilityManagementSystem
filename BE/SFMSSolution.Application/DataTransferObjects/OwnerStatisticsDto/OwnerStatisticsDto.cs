using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.DataTransferObjects.OwnerStatisticsDto
{
    public class OwnerStatisticsDto
    {
        public decimal RevenueThisMonth { get; set; }
        public int BookingsThisMonth { get; set; }
        public int BookingsToday { get; set; }
        public int TotalEvents { get; set; }
        public int TotalFacilities { get; set; }
    }
}
