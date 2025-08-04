using SFMSSolution.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.DataTransferObjects.OwnerStatisticsDto
{
    public class RevenueFilterRequestDto
    {
        public Guid OwnerId { get; set; }
        public Guid? FacilityId { get; set; } // Optional filter
        public int? Month { get; set; }
        public int? Year { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public Guid? SlotId { get; set; }
        public BookingStatus? Status { get; set; }


    }
}
