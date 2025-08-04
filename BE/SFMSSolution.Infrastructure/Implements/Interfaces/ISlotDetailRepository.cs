using SFMS.Infrastructure.Repositories;
using SFMSSolution.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Infrastructure.Implements.Interfaces
{
    public interface ISlotDetailRepository : IGenericRepository<SlotDetail>
    {
        Task<SlotDetail?> GetBySlotAndTimeAsync(Guid slotId, DateTime date, TimeSpan startTime, TimeSpan endTime);
        Task<bool> AnySlotDetailsExistInRangeAsync(Guid slotId, DateTime startDate, DateTime endDate, TimeSpan startTime, TimeSpan endTime);
        Task<List<SlotDetail>> GetAllPendingAsync();
        Task<List<SlotDetail>> GetByFacilityIdAndDateRangeAsync(Guid facilityId, DateTime fromDate, DateTime toDate);
    }

}
