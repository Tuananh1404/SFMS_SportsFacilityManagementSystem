using AutoMapper;
using SFMSSolution.Application.DataTransferObjects.OwnerStatisticsDto;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
using SFMSSolution.Response;

namespace SFMSSolution.Application.Services.FacilityStatistics
{
    public class StatisticsService : IStatisticsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public StatisticsService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ApiResponse<decimal>> GetMonthlyRevenueAsync(Guid ownerId, int month, int year)
        {
            var revenue = await _unitOfWork.StatisticsRepository.GetMonthlyRevenueAsync(ownerId, month, year);
            return new ApiResponse<decimal>(revenue);
        }

        public async Task<ApiResponse<int>> GetMonthlyBookingCountAsync(Guid ownerId, int month, int year)
        {
            var count = await _unitOfWork.StatisticsRepository.GetMonthlyBookingCountAsync(ownerId, month, year);
            return new ApiResponse<int>(count);
        }

        public async Task<ApiResponse<int>> GetTodayBookingCountAsync(Guid ownerId)
        {
            var count = await _unitOfWork.StatisticsRepository.GetTodayBookingCountAsync(ownerId, DateTime.Today);
            return new ApiResponse<int>(count);
        }

        public async Task<ApiResponse<int>> GetTotalFacilityCountAsync(Guid ownerId)
        {
            var count = await _unitOfWork.StatisticsRepository.GetTotalFacilityCountAsync(ownerId);
            return new ApiResponse<int>(count);
        }

        public async Task<ApiResponse<int>> GetTotalEventCountAsync(Guid ownerId)
        {
            var count = await _unitOfWork.StatisticsRepository.GetTotalEventCountAsync(ownerId);
            return new ApiResponse<int>(count);
        }
        public async Task<ApiResponse<List<MonthlyBookingCountDto>>> GetMonthlyBookingStatsAsync(Guid ownerId, int month, int year)
        {
            var data = await _unitOfWork.StatisticsRepository.GetMonthlyBookingStatsAsync(ownerId, month, year);

            var result = data.Select(x => new MonthlyBookingCountDto
            {
                FacilityName = x.FacilityName,
                BookingCount = x.BookingCount
            }).ToList();

            return new ApiResponse<List<MonthlyBookingCountDto>>(result);
        }




        public async Task<ApiResponse<List<MonthlyRevenueDetailDto>>> GetMonthlyRevenueDetailAsync(Guid ownerId, RevenueFilterRequestDto reviceDto)
        {
            var data = await _unitOfWork.StatisticsRepository.GetMonthlyRevenueDetailAsync(
                ownerId,
                reviceDto.FromDate,
                reviceDto.ToDate,
                reviceDto.FacilityId,
                reviceDto.SlotId,
                reviceDto.Status // ✅ Truyền status mới
            );

            var result = data.Select(b => new MonthlyRevenueDetailDto
            {
                BookingId = b.Id,
                FacilityName = b.Facility.Name,
                BookingDate = b.BookingDate.Date,
                StartTime = (TimeSpan)b.StartTime,
                EndTime = (TimeSpan)b.EndTime,
                Price = b.FinalPrice,
                Status = b.Status.ToString(),
                SlotId = b.FacilityTimeSlotId
            }).ToList();

            return new ApiResponse<List<MonthlyRevenueDetailDto>>(result);
        }


        public async Task<List<Booking>> GetBookingsByOwnerAsync(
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
             )
        {
            return await _unitOfWork.StatisticsRepository.GetBookingsByOwnerAsync(
                ownerId,
                fromDate,
                toDate,
                facilityId,
                status,
                customerName,
                bookingCode,
                customerPhone,
                slotId,
                startTime, // ✅ đúng thứ tự
                endTime    // ✅ đúng thứ tự
            );
        }
    }
}