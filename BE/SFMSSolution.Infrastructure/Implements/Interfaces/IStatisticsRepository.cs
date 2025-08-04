using SFMSSolution.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace SFMSSolution.Infrastructure.Implements.Interfaces
{
    public interface IStatisticsRepository
    {
        Task<decimal> GetMonthlyRevenueAsync(Guid ownerId, int month, int year);
        Task<int> GetMonthlyBookingCountAsync(Guid ownerId, int month, int year);
        Task<int> GetTodayBookingCountAsync(Guid ownerId, DateTime today);
        Task<int> GetTotalEventCountAsync(Guid ownerId);
        Task<int> GetTotalFacilityCountAsync(Guid ownerId);
        Task<List<(string FacilityName, int BookingCount)>> GetMonthlyBookingStatsAsync(Guid ownerId, int month, int year);
        Task<List<Booking>> GetMonthlyRevenueDetailAsync(
                           Guid ownerId,
                           DateTime? fromDate,
                           DateTime? toDate,
                           Guid? facilityId,
                           Guid? slotId,
                           BookingStatus? status// ✅ Thêm tham số mới
                       );
        Task<List<Booking>> GetBookingsByOwnerAsync(
                           Guid ownerId,
                           DateTime? fromDate,
                           DateTime? toDate,
                           Guid? facilityId,
                           BookingStatus? status,
                           string? customerName,
                           string? bookingCode,
                           string? customerPhone,
                           Guid? slotId,
                           string? startTime,
                           string? endTime
                       );

    }
}
