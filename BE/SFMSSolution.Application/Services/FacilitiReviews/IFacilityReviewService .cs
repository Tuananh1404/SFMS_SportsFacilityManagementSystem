using SFMSSolution.Application.DataTransferObjects.Facility;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.Services.FacilitiReviews
{
    public interface IFacilityReviewService
    {

        Task<(List<FacilityReviewDto> Reviews, int TotalCount)> GetReviewsByFacilityAsync
            (Guid facilityId, int pageNumber, int pageSize);

        Task<FacilityReview?> HasUserReviewedAsync(Guid userId, Guid bookingId);

        Task<ApiResponse<string>> CreateReviewAsync(FacilityReviewDto dto);
        Task<ApiResponse<string>> UpdateReviewAsync(FacilityReviewDto dto);
        Task<ApiResponse<string>> DeleteReviewAsync(Guid id);
        Task<(IEnumerable<FacilityReviewDto> Reviews, int TotalCount)> GetAllReviewsAsync(int pageNumber, int pageSize);

    }
}
