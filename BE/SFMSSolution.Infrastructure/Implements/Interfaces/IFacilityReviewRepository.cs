using SFMS.Infrastructure.Repositories;
using SFMSSolution.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Infrastructure.Implements.Interfaces
{
    public interface IFacilityReviewRepository : IGenericRepository<FacilityReview>
    {
        Task<IEnumerable<FacilityReview>> GetReviewsByFacilityIdAsync(Guid facilityId);
        Task<FacilityReview?> GetReviewByUserAndBookingAsync(Guid userId, Guid bookingId);
        Task<(List<FacilityReview> Reviews, int TotalCount)> GetAllReviewsAsync(int pageNumber, int pageSize);

    }
}
