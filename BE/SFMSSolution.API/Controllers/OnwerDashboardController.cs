using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SFMSSolution.Application.DataTransferObjects.Booking;
using SFMSSolution.Application.DataTransferObjects.OwnerStatisticsDto;
using SFMSSolution.Application.Services.FacilityStatistics;
using SFMSSolution.Application.Services.FacilityStatistics.Request;
using SFMSSolution.Domain.Enums;

namespace SFMSSolution.API.Controllers
{
    [Authorize(Policy = "Owner")]
    [Route("api/owner/statistics")]
    [ApiController]
    public class OwnerStatisticsController : ControllerBase
    {
        private readonly IStatisticsService _statisticsService;
        private readonly IMapper _mapper;


        public OwnerStatisticsController(IStatisticsService statisticsService, IMapper mapper)
        {
            _statisticsService = statisticsService;
            _mapper = mapper;
        }

        [HttpGet("monthly-revenue")]
        public async Task<IActionResult> GetMonthlyRevenue(int month, int year)
        {
            var ownerId = User.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(ownerId)) return Unauthorized();

            var result = await _statisticsService.GetMonthlyRevenueAsync(Guid.Parse(ownerId), month, year);
            return Ok(result);
        }

        [HttpGet("monthly-booking-count")]
        public async Task<IActionResult> GetMonthlyBookingCount(int month, int year)
        {
            var ownerId = User.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(ownerId)) return Unauthorized();

            var result = await _statisticsService.GetMonthlyBookingCountAsync(Guid.Parse(ownerId), month, year);
            return Ok(result);
        }

        [HttpGet("total-bookings-today")]
        public async Task<IActionResult> GetTodayBookings()
        {
            var ownerId = User.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(ownerId)) return Unauthorized();

            var result = await _statisticsService.GetTodayBookingCountAsync(Guid.Parse(ownerId));
            return Ok(result);
        }

        [HttpGet("total-facilities")]
        public async Task<IActionResult> GetTotalFacilities()
        {
            var ownerId = User.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(ownerId)) return Unauthorized();

            var result = await _statisticsService.GetTotalFacilityCountAsync(Guid.Parse(ownerId));
            return Ok(result);
        }

        [HttpGet("total-events")]
        public async Task<IActionResult> GetTotalEvents()
        {
            var ownerId = User.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(ownerId)) return Unauthorized();

            var result = await _statisticsService.GetTotalEventCountAsync(Guid.Parse(ownerId));
            return Ok(result);
        }

        [HttpGet("chart-bookings-month")]
        public async Task<IActionResult> GetMonthlyBookingChart()
        {
            var ownerId = User.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(ownerId))
                return Unauthorized();

            var result = await _statisticsService.GetMonthlyBookingStatsAsync(Guid.Parse(ownerId), DateTime.Now.Month, DateTime.Now.Year);
            return Ok(result);
        }
        [HttpGet("monthly-revenue-detail")]
        public async Task<IActionResult> GetMonthlyRevenueDetail(
        [FromQuery] int month,
        [FromQuery] int year,
        [FromQuery] Guid? facilityId = null,
        [FromQuery] Guid? slotId = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] BookingStatus? status = null // ✅ Thêm status
    )
        {
            var ownerId = User.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(ownerId)) return Unauthorized();

            var reviceDto = new RevenueFilterRequestDto
            {
                OwnerId = Guid.Parse(ownerId),
                Month = month,
                Year = year,
                FacilityId = facilityId,
                SlotId = slotId,
                FromDate = fromDate,
                ToDate = toDate,
                Status = status // ✅ Gán vào DTO
            };

            var result = await _statisticsService.GetMonthlyRevenueDetailAsync(Guid.Parse(ownerId), reviceDto);
            return Ok(result);
        }

        [HttpGet("owner-bookings")]
        public async Task<IActionResult> GetBookingsByOwner([FromQuery] BookingFilterRequestDto filterDto)
        {
            var ownerId = User.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type == "id")?.Value;
            if (string.IsNullOrEmpty(ownerId)) return Unauthorized();

            var raw = await _statisticsService.GetBookingsByOwnerAsync(
                Guid.Parse(ownerId),
                filterDto.FromDate,
                filterDto.ToDate,
                filterDto.FacilityId,
                filterDto.Status,
                filterDto.CustomerName,
                filterDto.BookingCode,
                filterDto.CustomerPhone,
                filterDto.SlotId,
                filterDto.StartTime, // ✅ thêm
                filterDto.EndTime    // ✅ thêm
            );

            var result = _mapper.Map<List<BookingDto>>(raw);
            return Ok(result);
        }

    }

}