using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Polly;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Infrastructure.Database.AppDbContext;
using SFMSSolution.Infrastructure.Implements.Interfaces;
using SFMSSolution.Infrastructure.Implements.Repositories;
using System;
using System.Threading.Tasks;

namespace SFMSSolution.Infrastructure.Implements.UnitOfWorks
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SFMSDbContext _context;
        private readonly UserManager<User> _userManager;

        // Khai báo các private field cho repository
        private IUserRepository _adminRepository;
        private IBookingRepository _bookingRepository;
        private IFacilityRepository _facilityRepository;
        private IEventRepository _eventRepository;
        private IFacilityPriceRepository _facilityPriceRepository;
        private IFacilityTimeSlotRepository _facilityTimeSlotRepository;
        private IEmailTemplateRepository _emailTemplateRepository;
        private ISlotDetailRepository _slotDetailRepository;
        private IFacilityReviewRepository _facilityReviewRepository;
        private StatisticsRepository _statisticsRepository;
        private IBannerRepository _bannerRepository;
        private IBannerImgRepository _bannerImgRepository;

        public UnitOfWork(SFMSDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Triển khai property cho mỗi repository, sử dụng lazy initialization
        public IUserRepository AdminRepository
            => _adminRepository ??= new UserRepository(_context, _userManager);

        public IBookingRepository BookingRepository
            => _bookingRepository ??= new BookingRepository(_context);

        public IFacilityRepository FacilityRepository
            => _facilityRepository ??= new FacilityRepository(_context);

        public IEventRepository EventRepository
            => _eventRepository ??= new EventRepository(_context);

        public IFacilityPriceRepository FacilityPriceRepository
            => _facilityPriceRepository ??= new FacilityPriceRepository(_context);

        public IFacilityTimeSlotRepository FacilityTimeSlotRepository
           => _facilityTimeSlotRepository ??= new FacilityTimeSlotRepository(_context);
        public IEmailTemplateRepository EmailTemplateRepository
           => _emailTemplateRepository ??= new EmailTemplateRepository(_context);
        public ISlotDetailRepository SlotDetailRepository
           => _slotDetailRepository ??= new SlotDetailRepository(_context);
        public IFacilityReviewRepository FacilityReviewRepository
            => _facilityReviewRepository ??= new FacilityReviewRepository(_context);
        public IStatisticsRepository StatisticsRepository
        => _statisticsRepository ??= new StatisticsRepository(_context);
        public IBannerRepository BannerRepository
        => _bannerRepository ??= new BannerRepository(_context);

        public IBannerImgRepository BannerImgRepository
         => _bannerImgRepository ??= new BannerImgRepository(_context);

        // Triển khai phương thức CompleteAsync
        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        // Triển khai IDisposable
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}