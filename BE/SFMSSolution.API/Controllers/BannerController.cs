using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SFMSSolution.Application.DataTransferObjects.Banner.Request;
using SFMSSolution.Application.Services.Banners;
using System.Security.Claims;

namespace SFMSSolution.API.Controllers
{
    [ApiController]
    [Route("api/banner")]
    public class BannerController : ControllerBase
    {
        private readonly IBannerService _bannerService;

        public BannerController(IBannerService bannerService)
        {
            _bannerService = bannerService;
        }

        [AllowAnonymous]
        [HttpGet("get-banner-by-id/{id:Guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _bannerService.GetBannerByIdAsync(id);
            return result == null ? NotFound("Banner not found.") : Ok(result);
        }

        [AllowAnonymous]
        [HttpGet("get-all-banners")]
        public async Task<IActionResult> GetAllBanners()
        {
            var banners = await _bannerService.GetAllBannersAsync();
            return Ok(new { Data = banners });
        }

        [Authorize(Policy = "Owner")]
        [HttpGet("get-banners-by-owner")]
        public async Task<IActionResult> GetByOwner([FromQuery] string? title, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var ownerIdStr = User.FindFirstValue("sub");
            if (!Guid.TryParse(ownerIdStr, out var ownerId))
                return Unauthorized("Invalid token");

            var (banners, total) = await _bannerService.GetBannersByOwnerAsync(ownerId, title, pageNumber, pageSize);
            return Ok(new { Data = banners, TotalCount = total, CurrentPage = pageNumber, PageSize = pageSize });
        }

        [Authorize(Policy = "Owner")]
        [HttpPost("create-banner")]
        public async Task<IActionResult> Create([FromBody] BannerCreateRequestDto request)
        {
            var ownerIdStr = User.FindFirstValue("sub");
            if (!Guid.TryParse(ownerIdStr, out var ownerId))
                return Unauthorized("Invalid owner ID.");

            var result = await _bannerService.CreateBannerAsync(request, ownerId);
            return result.Success ? Ok(new { Message = result.Message }) : BadRequest(result.Message);
        }

        [Authorize(Policy = "Owner")]
        [HttpPut("update-banner")]
        public async Task<IActionResult> Update([FromBody] BannerUpdateRequestDto request)
        {
            var result = await _bannerService.UpdateBannerAsync(request);
            return result.Success ? Ok(new { Message = result.Message }) : NotFound(result.Message);
        }

        [Authorize(Policy = "Owner")]
        [HttpDelete("delete-banner/{id:Guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _bannerService.DeleteBannerAsync(id);
            return result.Success ? Ok(new { Message = result.Message }) : NotFound(result.Message);
        }
    }
}
