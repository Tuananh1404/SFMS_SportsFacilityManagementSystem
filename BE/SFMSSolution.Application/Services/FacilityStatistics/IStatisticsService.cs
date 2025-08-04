using SFMSSolution.Application.DataTransferObjects.OwnerStatisticsDto;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Response;

namespace SFMSSolution.Application.Services.FacilityStatistics
{
    public interface IStatisticsService
    {
        Task<ApiResponse<decimal>> GetMonthlyRevenueAsync(Guid ownerId, int month, int year);
        Task<ApiResponse<int>> GetMonthlyBookingCountAsync(Guid ownerId, int month, int year);
        Task<ApiResponse<int>> GetTodayBookingCountAsync(Guid ownerId);
        Task<ApiResponse<int>> GetTotalFacilityCountAsync(Guid ownerId);
        Task<ApiResponse<int>> GetTotalEventCountAsync(Guid ownerId);
        Task<ApiResponse<List<MonthlyBookingCountDto>>> GetMonthlyBookingStatsAsync(Guid ownerId, int month, int year);
        Task<ApiResponse<List<MonthlyRevenueDetailDto>>> GetMonthlyRevenueDetailAsync(Guid ownerId, RevenueFilterRequestDto reviceDto);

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
                   string? startTime,  // ✅ đúng thứ tự
                 string? endTime     // ✅ đúng thứ tự
             );



    }
}
