using AutoMapper;
using SFMSSolution.Application.DataTransferObjects.Facility;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
using SFMSSolution.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.Services.FacilitiReviews
{
    public class FacilityReviewService : IFacilityReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public FacilityReviewService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<(List<FacilityReviewDto> Reviews, int TotalCount)> GetReviewsByFacilityAsync(Guid facilityId, int pageNumber, int pageSize)
        {
            // Lấy tất cả review của facility
            var allReviews = await _unitOfWork.FacilityReviewRepository.GetReviewsByFacilityIdAsync(facilityId);

            // Lọc duy nhất theo BookingId + UserId (tránh bản ghi trùng nếu có)
            var distinctReviews = allReviews
                .GroupBy(r => new { r.BookingId, r.UserId })
                .Select(g => g.OrderByDescending(r => r.CreatedDate).First())
                .ToList();

            // Tổng số lượng trước phân trang
            var totalCount = distinctReviews.Count;

            // Phân trang
            var pagedReviews = distinctReviews
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Mapping
            var mappedReviews = _mapper.Map<List<FacilityReviewDto>>(pagedReviews);
            return (mappedReviews, totalCount);
        }



        public async Task<FacilityReview?> HasUserReviewedAsync(Guid userId, Guid bookingId)
        {
            return await _unitOfWork.FacilityReviewRepository
                .GetReviewByUserAndBookingAsync(userId, bookingId);
        }



        public async Task<ApiResponse<string>> CreateReviewAsync(FacilityReviewDto dto)
        {
            var entity = _mapper.Map<FacilityReview>(dto);
            await _unitOfWork.FacilityReviewRepository.AddAsync(entity);
            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? new ApiResponse<string>(string.Empty, "Gửi đánh giá thành công!")
                : new ApiResponse<string>("Gửi đánh giá thất bại!");
        }
        public async Task<ApiResponse<string>> UpdateReviewAsync(FacilityReviewDto dto)
        {
            if (dto.Id == Guid.Empty)
                return new ApiResponse<string>("Id đánh giá không hợp lệ.");

            var existing = await _unitOfWork.FacilityReviewRepository.GetByIdAsync(dto.Id);
            if (existing == null)
                return new ApiResponse<string>("Không tìm thấy đánh giá.");

            // Chỉ cập nhật các trường cần thiết
            existing.Comment = dto.Comment;
            existing.Rating = dto.Rating;
            existing.UpdatedDate = DateTime.UtcNow;

            await _unitOfWork.FacilityReviewRepository.UpdateAsync(existing);
            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? new ApiResponse<string>("", "Cập nhật đánh giá thành công!")
                : new ApiResponse<string>("Cập nhật đánh giá thất bại!");
        }


        public async Task<ApiResponse<string>> DeleteReviewAsync(Guid id)
        {
            var existing = await _unitOfWork.FacilityReviewRepository.GetByIdAsync(id);
            if (existing == null)
                return new ApiResponse<string>("Không tìm thấy đánh giá.");

            await _unitOfWork.FacilityReviewRepository.DeleteAsync(id);
            var result = await _unitOfWork.CompleteAsync();

            return result > 0
                ? new ApiResponse<string>("", "Xóa đánh giá thành công!")
                : new ApiResponse<string>("Xóa đánh giá thất bại!");
        }
        public async Task<(IEnumerable<FacilityReviewDto> Reviews, int TotalCount)> GetAllReviewsAsync(int pageNumber, int pageSize)
        {
            var (reviews, totalCount) = await _unitOfWork.FacilityReviewRepository.GetAllReviewsAsync(pageNumber, pageSize);
            var mapped = _mapper.Map<IEnumerable<FacilityReviewDto>>(reviews);
            return (mapped, totalCount);
        }



    }
}

