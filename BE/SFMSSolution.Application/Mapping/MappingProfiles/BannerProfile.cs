using AutoMapper;
using SFMSSolution.Application.DataTransferObjects.Banner.Request;
using SFMSSolution.Application.DataTransferObjects.Banner;
using SFMSSolution.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.Application.Mapping.MappingProfiles
{
    public class BannerProfile : Profile
    {
        public BannerProfile()
        {
            // Entity → DTO
            CreateMap<Banner, BannerDto>();
            CreateMap<BannerImg, BannerImgDto>();

            // Create DTO → Entity
            CreateMap<BannerCreateRequestDto, Banner>();
            CreateMap<BannerImgCreateRequestDto, BannerImg>();

            // Update DTO → Entity
            CreateMap<BannerUpdateRequestDto, Banner>();
            CreateMap<BannerImgUpdateRequestDto, BannerImg>();
        }
    }
}
