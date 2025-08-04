using AutoMapper;
using SFMSSolution.Application.DataTransferObjects.Banner;
using SFMSSolution.Application.DataTransferObjects.Banner.Request;
using SFMSSolution.Application.Extensions;
using SFMSSolution.Application.Services.Banners;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
using SFMSSolution.Response;

namespace SFMSSolution.Application.Services
{
    public class BannerService : IBannerService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BannerService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<BannerDto?> GetBannerByIdAsync(Guid id)
        {
            var banner = await _unitOfWork.BannerRepository.GetBannerByIdAsync(id);
            return banner == null ? null : _mapper.Map<BannerDto>(banner);
        }

        public async Task<List<BannerDto>> GetAllBannersAsync()
        {
            var allBanners = await _unitOfWork.BannerRepository.GetAllWithImagesAsync();
            return _mapper.Map<List<BannerDto>>(allBanners.ToList());
        }

        public async Task<(IEnumerable<BannerDto> Banners, int TotalCount)> GetBannersByOwnerAsync(Guid ownerId, string? title, int pageNumber, int pageSize)
        {
            var banners = await _unitOfWork.BannerRepository.GetBannersByOwnerIdAsync(ownerId);

            if (!string.IsNullOrWhiteSpace(title))
            {
                var normalizedTitle = title.Trim().ToLower().RemoveDiacritics();
                banners = banners.Where(b =>
                    b.Title != null &&
                    b.Title.Trim().ToLower().RemoveDiacritics().Contains(normalizedTitle)).ToList();
            }

            var totalCount = banners.Count();

            var paged = banners
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var mapped = _mapper.Map<IEnumerable<BannerDto>>(paged);
            return (mapped, totalCount);
        }

        public async Task<ApiResponse<string>> CreateBannerAsync(BannerCreateRequestDto request, Guid ownerId)
        {
            var banner = _mapper.Map<Banner>(request);
            banner.OwnerId = ownerId;

            await _unitOfWork.BannerRepository.AddAsync(banner);
            await _unitOfWork.CompleteAsync();
            return new ApiResponse<string>(string.Empty, "Banner created successfully.");
        }

        public async Task<ApiResponse<string>> UpdateBannerAsync(BannerUpdateRequestDto request)
        {
            var existing = await _unitOfWork.BannerRepository.GetBannerByIdAsync(request.Id);
            if (existing == null)
                return new ApiResponse<string>("Banner not found.");

            _mapper.Map(request, existing);
            await _unitOfWork.BannerRepository.UpdateAsync(existing);
            await _unitOfWork.CompleteAsync();
            return new ApiResponse<string>(string.Empty, "Banner updated successfully.");
        }

        public async Task<ApiResponse<string>> DeleteBannerAsync(Guid id)
        {
            var existing = await _unitOfWork.BannerRepository.GetBannerByIdAsync(id);
            if (existing == null)
                return new ApiResponse<string>("Banner not found.");

            await _unitOfWork.BannerRepository.DeleteAsync(id);
            await _unitOfWork.CompleteAsync();
            return new ApiResponse<string>(string.Empty, "Banner deleted successfully.");
        }
    }
}