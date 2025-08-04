using Microsoft.EntityFrameworkCore;
using SFMS.Infrastructure.Repositories;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Infrastructure.Database.AppDbContext;
using SFMSSolution.Infrastructure.Implements.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Infrastructure.Implements.Repositories
{
    public class FacilityReviewRepository : GenericRepository<FacilityReview>, IFacilityReviewRepository
    {
        public FacilityReviewRepository(SFMSDbContext context) : base(context) { }

        public async Task<IEnumerable<FacilityReview>> GetReviewsByFacilityIdAsync(Guid facilityId)
        {
                    return await _dbSet
                .Where(r => r.FacilityId == facilityId)
                .Include(r => r.User)
                .ToListAsync();
        }

        public async Task<FacilityReview?> GetReviewByUserAndBookingAsync(Guid userId, Guid bookingId)
        {
            return await _dbSet.FirstOrDefaultAsync(r => r.UserId == userId && r.BookingId == bookingId);
        }
        public async Task<(List<FacilityReview> Reviews, int TotalCount)> GetAllReviewsAsync(int pageNumber, int pageSize)
        {
            var query = _context.FacilityReviews
                .Include(r => r.Facility)
                .Include(r => r.User);

            var totalCount = await query.CountAsync();

            var reviews = await query
                .OrderByDescending(r => r.CreatedDate)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (reviews, totalCount);
        }


    }
}
