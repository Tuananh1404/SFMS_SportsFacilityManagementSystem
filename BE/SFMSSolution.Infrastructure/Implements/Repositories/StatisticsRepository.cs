using Microsoft.EntityFrameworkCore;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Infrastructure.Database.AppDbContext;
using SFMSSolution.Infrastructure.Implements.Interfaces;

namespace SFMSSolution.Infrastructure.Implements.Repositories
{
    public class StatisticsRepository : IStatisticsRepository
    {
        private readonly SFMSDbContext _context;

        public StatisticsRepository(SFMSDbContext context)
        {
            _context = context;
        }
        public async Task<decimal> GetMonthlyRevenueAsync(Guid ownerId, int month, int year)
        {
            var bookings = await _context.Bookings
                .Where(b => b.Facility.OwnerId == ownerId
                            && b.BookingDate.Month == month
                            && b.BookingDate.Year == year
                            && (b.Status == BookingStatus.Completed || b.Status == BookingStatus.Confirmed))
                .Select(b => new
                {
                    b.Status,
                    b.FinalPrice
                })
                .ToListAsync();

            decimal totalRevenue = 0;

            foreach (var booking in bookings)
            {
                if (booking.Status == BookingStatus.Completed)
                    totalRevenue += booking.FinalPrice;
                else if (booking.Status == BookingStatus.Confirmed)
                    totalRevenue += booking.FinalPrice * 0.3M; // giữ 30% tiền cọc
            }

            return totalRevenue;
        }



        public async Task<int> GetMonthlyBookingCountAsync(Guid ownerId, int month, int year)
        {
            return await _context.Bookings
                .CountAsync(b => b.Facility.OwnerId == ownerId
                                 && b.BookingDate.Month == month
                                 && b.BookingDate.Year == year);
        }

        public async Task<int> GetTodayBookingCountAsync(Guid ownerId, DateTime today)
        {
            return await _context.Bookings
                .CountAsync(b => b.Facility.OwnerId == ownerId
                                 && b.BookingDate.Date == today.Date);
        }

        public async Task<int> GetTotalEventCountAsync(Guid ownerId)
        {
            return await _context.Events
                .CountAsync(e => e.OwnerId == ownerId);
        }

        public async Task<int> GetTotalFacilityCountAsync(Guid ownerId)
        {
            return await _context.Facilities
                .CountAsync(f => f.OwnerId == ownerId);
        }
        public async Task<List<(string FacilityName, int BookingCount)>> GetMonthlyBookingStatsAsync(Guid ownerId, int month, int year)
        {
            return await _context.Bookings
                .Where(b => b.Facility.OwnerId == ownerId
                         && b.BookingDate.Month == month
                         && b.BookingDate.Year == year
                         && b.Status == BookingStatus.Completed)
                .GroupBy(b => b.Facility.Name)
                .Select(g => new ValueTuple<string, int>(g.Key, g.Count()))
                .ToListAsync();
        }




        public async Task<List<Booking>> GetMonthlyRevenueDetailAsync(
                            Guid ownerId,
                            DateTime? fromDate,
                            DateTime? toDate,
                            Guid? facilityId,
                            Guid? slotId,
                            BookingStatus? status
                        )
        {
            var query = _context.Bookings
                 .Include(b => b.Facility)
                .Include(b => b.FacilityTimeSlot) 
                .Where(b => b.Facility.OwnerId == ownerId)
                .AsQueryable();

            if (fromDate.HasValue)
            {
                query = query.Where(b => b.BookingDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(b => b.BookingDate <= toDate.Value);
            }

            if (facilityId.HasValue)
            {
                query = query.Where(b => b.FacilityId == facilityId.Value);
            }
            if (status.HasValue)
            {
                query = query.Where(b => b.Status == status.Value); // ✅ Lọc theo status
            }


            if (slotId.HasValue)
            {
                query = query.Where(b => b.FacilityTimeSlotId == slotId.Value); // ✅ Điều kiện lọc slot
            }

            return await query.ToListAsync();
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
                         string? startTime,
                         string? endTime
                     )
        {
            var query = _context.Bookings
                .Include(x => x.Facility).ThenInclude(f => f.Owner)
                .Include(x => x.User)
                .Include(x => x.FacilityTimeSlot)
                .Where(x => x.Facility.OwnerId == ownerId)
                .AsQueryable(); ;

            if (fromDate.HasValue)
                query = query.Where(x => x.BookingDate >= fromDate.Value.Date);

            if (toDate.HasValue)
                query = query.Where(x => x.BookingDate <= toDate.Value.Date);

            if (facilityId.HasValue)
                query = query.Where(x => x.FacilityId == facilityId.Value);

            if (status.HasValue)
                query = query.Where(x => x.Status == status.Value);

            if (!string.IsNullOrWhiteSpace(customerName))
                query = query.Where(x =>
                    x.CustomerName != null &&
                    x.CustomerName.ToLower().Contains(customerName.ToLower()));

            if (!string.IsNullOrWhiteSpace(bookingCode))
                query = query.Where(x =>
                    x.Id.ToString().ToLower().Contains(bookingCode.ToLower()));

            if (!string.IsNullOrWhiteSpace(customerPhone))
                query = query.Where(x =>
                    x.CustomerPhone != null &&
                    x.CustomerPhone.Contains(customerPhone));

            if (slotId.HasValue)
                query = query.Where(x => x.FacilityTimeSlotId == slotId.Value);

            if (!string.IsNullOrWhiteSpace(startTime))
            {
                if (TimeSpan.TryParse(startTime, out var parsedStart))
                    query = query.Where(x => x.StartTime == parsedStart);
            }

            if (!string.IsNullOrWhiteSpace(endTime))
            {
                if (TimeSpan.TryParse(endTime, out var parsedEnd))
                    query = query.Where(x => x.EndTime == parsedEnd);
            }


            return await query.OrderByDescending(x => x.BookingDate).ToListAsync();
        }



    }
}

