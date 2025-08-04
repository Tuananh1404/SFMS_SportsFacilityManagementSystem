using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.DataTransferObjects.OwnerStatisticsDto
{
    public class MonthlyRevenueDto
    {
        public Guid FacilityId { get; set; }
        public string FacilityName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
    }
}
