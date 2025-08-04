using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SFMSSolution.Application.DataTransferObjects.Facility;
using SFMSSolution.Application.Services.FacilitiReviews;

namespace SFMSSolution.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacilityReviewController : ControllerBase
    {
        private readonly IFacilityReviewService _facilityReviewService;

        public FacilityReviewController(IFacilityReviewService facilityReviewService)
        {
            _facilityReviewService = facilityReviewService;
        }

        [HttpGet("get-reviews-by-facility")]
        public async Task<IActionResult> GetReviewsByFacility(Guid facilityId, int pageNumber = 1, int pageSize = 10)
        {
            var (reviews, totalCount) = await _facilityReviewService.GetReviewsByFacilityAsync(facilityId, pageNumber, pageSize);
            return Ok(new
            {
                data = reviews,
                totalCount
            });
        }


        [HttpGet("check-reviewed")]
        public async Task<IActionResult> CheckIfReviewed(Guid userId, Guid bookingId)
        {
            var review = await _facilityReviewService.HasUserReviewedAsync(userId, bookingId);

            if (review == null)
            {
                return Ok(new
                {
                    success = true,
                    message = "Chưa đánh giá",
                    data = false
                });
            }

            return Ok(new
            {
                success = true,
                message = "Đã đánh giá",
                data = true,
                reviewId = review.Id
            });
        }
        [Authorize]
        [HttpPost("create")]
        public async Task<IActionResult> CreateReview([FromBody] FacilityReviewDto dto)
        {
            // Lấy userId từ token
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "sub" || c.Type == "id");
            if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
                return Unauthorized("Không thể xác định người dùng.");

            // Gán userId vào dto
            dto.UserId = userId;

            var result = await _facilityReviewService.CreateReviewAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }
        // CHỈ CHO Customer update review
        [Authorize]
        [HttpPut("update")]
        public async Task<IActionResult> UpdateReview([FromBody] FacilityReviewDto dto)
        {
            var result = await _facilityReviewService.UpdateReviewAsync(dto);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        // CHO CẢ Customer và Owner xoá review
        [Authorize]
        [HttpDelete("delete")]
        public async Task<IActionResult> DeleteReview(Guid id)
        {
            var result = await _facilityReviewService.DeleteReviewAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("by-owner")]
        public async Task<IActionResult> GetReviewsByOwner(
          [FromQuery] int pageNumber = 1,
          [FromQuery] int pageSize = 10)
        {
            var (reviews, totalCount) = await _facilityReviewService.GetAllReviewsAsync(pageNumber, pageSize);

            return Ok(new
            {
                Data = reviews,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            });
        }


    }
}
