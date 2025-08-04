using SFMSSolution.Application.DataTransferObjects.Banner;
using SFMSSolution.Application.DataTransferObjects.Banner.Request;
using SFMSSolution.Response;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SFMSSolution.Application.Services.Banners
{
    public interface IBannerService
    {
        Task<BannerDto?> GetBannerByIdAsync(Guid id);
        Task<List<BannerDto>> GetAllBannersAsync();
        Task<(IEnumerable<BannerDto> Banners, int TotalCount)> GetBannersByOwnerAsync(Guid ownerId, string? title, int pageNumber, int pageSize);
        Task<ApiResponse<string>> CreateBannerAsync(BannerCreateRequestDto request, Guid ownerId);
        Task<ApiResponse<string>> UpdateBannerAsync(BannerUpdateRequestDto request);
        Task<ApiResponse<string>> DeleteBannerAsync(Guid id);
    }
}