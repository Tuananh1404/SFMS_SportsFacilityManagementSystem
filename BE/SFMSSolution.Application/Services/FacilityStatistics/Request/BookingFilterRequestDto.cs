using SFMSSolution.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.Services.FacilityStatistics.Request
{
    public class BookingFilterRequestDto
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public Guid? FacilityId { get; set; }
        public BookingStatus? Status { get; set; }
        public string? CustomerName { get; set; }
        public string? BookingCode { get; set; }
        public string? CustomerPhone { get; set; }
        public Guid? SlotId { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }


    }
}
