using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using SFMSSolution.Application.DataTransferObjects.Booking.Request;
using SFMSSolution.Application.Services.Bookings;
using SFMSSolution.Application.Services.EmailTemplates;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
using SFMSSolution.Response;

namespace SFMSSolution.UnitTest.Services
{
    [TestFixture]
    public class BookingServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IMapper> _mapperMock;
        private Mock<UserManager<User>> _userManagerMock;
        private Mock<IEmailTemplateService> _emailTemplateServiceMock;
        private BookingService _bookingService;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            var store = new Mock<IUserStore<User>>();
            _userManagerMock = new Mock<UserManager<User>>(store.Object, null, null, null, null, null, null, null, null);
            _emailTemplateServiceMock = new Mock<IEmailTemplateService>();

            _bookingService = new BookingService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _userManagerMock.Object,
                _emailTemplateServiceMock.Object
            );
        }

        // Create booking
        [Test]
        public async Task CreateBookingAsync_ShouldReturnError_WhenTimeSlotAlreadyBooked()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.BookingRepository
                .IsTimeSlotBooked(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>()))
                .ReturnsAsync(true); // Slot đã booked

            var request = new BookingCreateRequestDto
            {
                FacilityId = Guid.NewGuid(),
                FacilityTimeSlotId = Guid.NewGuid(),
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10)
            };

            // Act
            var result = await _bookingService.CreateBookingAsync(request, Guid.NewGuid());

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Time slot is already booked.");
        }

        [Test]
        public async Task CreateBookingAsync_ShouldReturnError_WhenFacilityNotFound()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.BookingRepository.IsTimeSlotBooked(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>()))
                .ReturnsAsync(false);

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Facility)null); // Không tìm thấy Facility

            var request = new BookingCreateRequestDto
            {
                FacilityId = Guid.NewGuid(),
                FacilityTimeSlotId = Guid.NewGuid(),
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10)
            };

            // Act
            var result = await _bookingService.CreateBookingAsync(request, Guid.NewGuid());

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Facility not found.");
        }

        [Test]
        public async Task CreateBookingAsync_ShouldReturnError_WhenOwnerHasNoEmail()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.BookingRepository.IsTimeSlotBooked(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>()))
                .ReturnsAsync(false);

            var facility = new Facility
            {
                Id = Guid.NewGuid(),
                OwnerId = Guid.NewGuid()
            };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(facility);

            _userManagerMock.Setup(x => x.FindByIdAsync(facility.OwnerId.ToString()))
                .ReturnsAsync(new User { Id = facility.OwnerId, Email = "" }); // Owner không có email

            var request = new BookingCreateRequestDto
            {
                FacilityId = facility.Id,
                FacilityTimeSlotId = Guid.NewGuid(),
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10)
            };

            // Act
            var result = await _bookingService.CreateBookingAsync(request, Guid.NewGuid());

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Chủ sân không có email để gửi xác nhận.");
        }

        [Test]
        public async Task CreateBookingAsync_ShouldReturnWarning_WhenSendEmailFails()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.BookingRepository.IsTimeSlotBooked(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>()))
                .ReturnsAsync(false);

            var facility = new Facility
            {
                Id = Guid.NewGuid(),
                Name = "Test Facility",
                Address = "Test Address",
                OwnerId = Guid.NewGuid()
            };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(facility);

            var owner = new User { Id = facility.OwnerId, Email = "owner@test.com", FullName = "Owner Test" };

            _userManagerMock.Setup(x => x.FindByIdAsync(facility.OwnerId.ToString()))
                .ReturnsAsync(owner);

            _emailTemplateServiceMock
    .Setup(x => x.SendFromTemplateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>()))
    .ReturnsAsync(new ApiResponse<string>(false, "Email service error"));

            var request = new BookingCreateRequestDto
            {
                FacilityId = facility.Id,
                FacilityTimeSlotId = Guid.NewGuid(),
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10),
                CustomerName = "Customer",
                CustomerPhone = "0123456789",
                CustomerEmail = "customer@test.com",
                FinalPrice = 500_000
            };

            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetByTimeSlotIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new FacilityPrice { FinalPrice = 500_000 });

            // Act
            var result = await _bookingService.CreateBookingAsync(request, Guid.NewGuid());

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Contain("gửi email cho chủ sân thất bại");
        }

        [Test]
        public async Task CreateBookingAsync_ShouldReturnSuccess_WhenBookingAndEmailSent()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.BookingRepository.IsTimeSlotBooked(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>()))
                .ReturnsAsync(false);

            var facility = new Facility
            {
                Id = Guid.NewGuid(),
                Name = "Test Facility",
                Address = "Test Address",
                OwnerId = Guid.NewGuid()
            };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(facility);

            var owner = new User { Id = facility.OwnerId, Email = "owner@test.com", FullName = "Owner Test" };

            _userManagerMock.Setup(x => x.FindByIdAsync(facility.OwnerId.ToString()))
                .ReturnsAsync(owner);

            _emailTemplateServiceMock
                .Setup(x => x.SendFromTemplateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>()))
                .ReturnsAsync(new ApiResponse<string>(false, "Email service error"));

            var request = new BookingCreateRequestDto
            {
                FacilityId = facility.Id,
                FacilityTimeSlotId = Guid.NewGuid(),
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10),
                CustomerName = "Anh Tuan",
                CustomerPhone = "0974209211",
                CustomerEmail = "tuanta0107@gmail.com",
                FinalPrice = 500_000
            };

            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetByTimeSlotIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new FacilityPrice { FinalPrice = 500_000 });

            // Act
            var result = await _bookingService.CreateBookingAsync(request, Guid.NewGuid());

            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Contain("Booking request is sent to owner to confirm");
        }

        // GetBookingDetail
        [Test]
        public async Task GetBookingDetailAsync_ShouldReturnError_WhenBookingNotFound()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingByIdWithDetailsAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Booking)null);

            // Act
            var result = await _bookingService.GetBookingDetailAsync(Guid.NewGuid());

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Booking not found.");
        }

        [Test]
        public async Task GetBookingDetailAsync_ShouldReturnBookingDetail_WhenBookingExists()
        {
            // Arrange
            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                Facility = new Facility
                {
                    Name = "Test Facility",
                    Address = "Test Address",
                    OwnerId = Guid.NewGuid()
                },
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10),
                CustomerName = "Test Customer",
                Status = BookingStatus.Pending
            };

            var owner = new User
            {
                Id = booking.Facility.OwnerId,
                FullName = "Owner Name",
                Email = "owner@test.com",
                Phone = "0123456789"
            };

            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingByIdWithDetailsAsync(It.IsAny<Guid>()))
                .ReturnsAsync(booking);

            _userManagerMock.Setup(x => x.FindByIdAsync(booking.Facility.OwnerId.ToString()))
                .ReturnsAsync(owner);

            // Act
            var result = await _bookingService.GetBookingDetailAsync(booking.Id);

            // Assert
            result.Success.Should().BeTrue();
            result.Data.FacilityName.Should().Be("Test Facility");
            result.Data.OwnerFullName.Should().Be("Owner Name");
        }

        // GetBookingsByUserAsync
        [Test]
        public async Task GetBookingsByUserAsync_ShouldReturnEmptyList_WhenNoBookings()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingsByUserAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new List<Booking>());

            // Act
            var result = await _bookingService.GetBookingsByUserAsync(Guid.NewGuid());

            // Assert
            result.Should().BeEmpty();
        }

        [Test]
        public async Task GetBookingsByUserAsync_ShouldReturnListOfBookings_WhenBookingsExist()
        {
            // Arrange
            var facility = new Facility
            {
                Id = Guid.NewGuid(),
                Name = "Test Facility",
                Address = "Test Address",
                ImageUrl = "facility.jpg",
                OwnerId = Guid.NewGuid()
            };

            var bookings = new List<Booking>
    {
        new Booking
        {
            Id = Guid.NewGuid(),
            Facility = facility,
            BookingDate = DateTime.Today,
            StartTime = TimeSpan.FromHours(9),
            EndTime = TimeSpan.FromHours(10),
            FacilityTimeSlotId = Guid.NewGuid()
        }
    };

            var owner = new User
            {
                Id = facility.OwnerId,
                FullName = "Owner Name",
                Email = "owner@test.com",
                Phone = "0123456789"
            };

            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingsByUserAsync(It.IsAny<Guid>()))
                .ReturnsAsync(bookings);

            _userManagerMock.Setup(x => x.FindByIdAsync(facility.OwnerId.ToString()))
                .ReturnsAsync(owner);

            // Act
            var result = await _bookingService.GetBookingsByUserAsync(Guid.NewGuid());

            // Assert
            result.Should().NotBeEmpty();
            result.First().FacilityName.Should().Be("Test Facility");
            result.First().OwnerFullName.Should().Be("Owner Name");
        }

        // GetAllBooking 
        [Test]
        public async Task GetAllBookingsAsync_ShouldReturnEmptyList_WhenNoBookings()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetAllBookingsWithDetailsAsync(
                It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((Enumerable.Empty<Booking>(), 0));

            // Act
            var (bookings, totalCount) = await _bookingService.GetAllBookingsAsync(null, 1, 10);

            // Assert
            bookings.Should().BeEmpty();
            totalCount.Should().Be(0);
        }

        [Test]
        public async Task GetAllBookingsAsync_ShouldReturnListOfBookings_WhenBookingsExist()
        {
            // Arrange
            var facility = new Facility
            {
                Id = Guid.NewGuid(),
                Name = "Facility 1",
                Address = "Address 1",
                Owner = new User
                {
                    FullName = "Owner 1",
                    Phone = "0987654321"
                }
            };

            var bookings = new List<Booking>
    {
        new Booking
        {
            Id = Guid.NewGuid(),
            Facility = facility,
            FacilityId = facility.Id,
            BookingDate = DateTime.Today,
            StartTime = TimeSpan.FromHours(9),
            EndTime = TimeSpan.FromHours(10)
        }
    };

            _unitOfWorkMock.Setup(x => x.BookingRepository.GetAllBookingsWithDetailsAsync(
                It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((bookings, bookings.Count));

            // Act
            var (result, totalCount) = await _bookingService.GetAllBookingsAsync(null, 1, 10);

            // Assert
            result.Should().NotBeEmpty();
            totalCount.Should().Be(1);
            result.First().FacilityName.Should().Be("Facility 1");
            result.First().OwnerFullName.Should().Be("Owner 1");
        }
    }
}
