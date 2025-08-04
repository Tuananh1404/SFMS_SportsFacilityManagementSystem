using Microsoft.EntityFrameworkCore;
using SFMS.Infrastructure.Repositories;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Infrastructure.Database.AppDbContext;
using SFMSSolution.Infrastructure.Implements.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Infrastructure.Implements.Repositories
{
    public class SlotDetailRepository : GenericRepository<SlotDetail>, ISlotDetailRepository
    {
        private readonly SFMSDbContext _context;

        public SlotDetailRepository(SFMSDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<SlotDetail?> GetBySlotAndTimeAsync(Guid slotId, DateTime date, TimeSpan startTime, TimeSpan endTime)
        {
            return await _context.SlotDetails
                .FirstOrDefaultAsync(x =>
                    x.SlotId == slotId &&
                    x.Date.Date == date.Date &&
                    x.StartTime == startTime &&
                    x.EndTime == endTime);
        }

        public async Task<bool> AnySlotDetailsExistInRangeAsync(Guid slotId, DateTime startDate, DateTime endDate, TimeSpan startTime, TimeSpan endTime)
        {
            return await _context.SlotDetails.AnyAsync(sd =>
                sd.SlotId == slotId &&
                sd.Date >= startDate &&
                sd.Date <= endDate &&
                sd.StartTime >= startTime &&
                sd.EndTime <= endTime);
        }

        public async Task<List<SlotDetail>> GetAllPendingAsync()
        {
            return await _context.SlotDetails
                .Where(s => s.Status == SlotStatus.Pending)
                .ToListAsync();
        }

        public async Task<List<SlotDetail>> GetByFacilityIdAndDateRangeAsync(Guid facilityId, DateTime fromDate, DateTime toDate)
        {
            return await _context.SlotDetails
                .Include(x => x.FacilityTimeSlot)
                .Where(x => x.FacilityTimeSlot.FacilityId == facilityId && x.Date >= fromDate && x.Date <= toDate)
                .ToListAsync();
        }
    }
}
