using AutoMapper;
using SFMSSolution.Application.DataTransferObjects.Booking;
using SFMSSolution.Application.DataTransferObjects.OwnerStatisticsDto;
using SFMSSolution.Domain.Entities;

namespace SFMSSolution.Application.Mapping.MappingProfiles
{
    public class StatisticsProfile : Profile
    {
        public StatisticsProfile()
        {
            // Mapping cho thống kê đơn giản
            CreateMap<Booking, MonthlyRevenueDto>();
            CreateMap<Booking, MonthlyRevenueDetailDto>()
            .ForMember(dest => dest.SlotId, opt => opt.MapFrom(src => src.FacilityTimeSlotId)); // ✅ thêm dòng này
    

            // Mapping Booking → BookingDto cho màn quản lý đơn hàng của Owner
            CreateMap<Booking, BookingDto>()
                .ForMember(dest => dest.FacilityName, opt => opt.MapFrom(src => src.Facility.Name))
                .ForMember(dest => dest.FacilityAddress, opt => opt.MapFrom(src => src.Facility.Address))
                .ForMember(dest => dest.FacilityImageUrl, opt => opt.MapFrom(src => src.Facility.ImageUrl))
                .ForMember(dest => dest.OwnerFullName, opt => opt.MapFrom(src => src.Facility.Owner.FullName))
                .ForMember(dest => dest.OwnerPhone, opt => opt.MapFrom(src => src.Facility.Owner.Phone))
                .ForMember(dest => dest.OwnerEmail, opt => opt.MapFrom(src => src.Facility.Owner.Email))
                .ForMember(dest => dest.PayImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(dest => dest.FacilityId, opt => opt.MapFrom(src => src.FacilityId))
                .ForMember(dest => dest.SlotId, opt => opt.MapFrom(src => src.FacilityTimeSlotId))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
