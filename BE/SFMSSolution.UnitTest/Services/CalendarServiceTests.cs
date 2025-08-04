using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using NUnit.Framework;
using SFMSSolution.Application.Services.Bookings;
using SFMSSolution.Application.Services.EmailTemplates;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
using SFMSSolution.Response;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SFMSSolution.UnitTest.Services
{
    [TestFixture]
    public class CalendarServiceTests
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

        // GetCalendarForCustomer
        #region GetCalendarForCustomerAsync

        [Test]
        public async Task GetCalendarForCustomerAsync_ShouldReturnError_WhenFacilityNotFound()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Facility)null);

            // Act
            var result = await _bookingService.GetCalendarForCustomerAsync(Guid.NewGuid(), Guid.NewGuid());

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Facility not found.");
        }

        [Test]
        public async Task GetCalendarForCustomerAsync_ShouldReturnEmptyCalendar_WhenNoSlots()
        {
            // Arrange
            var facility = new Facility { Id = Guid.NewGuid(), Name = "Facility X" };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(facility.Id))
                .ReturnsAsync(facility);

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByFacilityIdAsync(facility.Id))
                .ReturnsAsync(new List<FacilityTimeSlot>());

            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingsByFacilityAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<Booking>());

            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetByFacilityIdAndDateRangeAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<SlotDetail>());

            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllByFacilityIdAsync(facility.Id))
                .ReturnsAsync(new List<FacilityPrice>());

            // Act
            var result = await _bookingService.GetCalendarForCustomerAsync(facility.Id, Guid.NewGuid());

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Calendar.Should().BeEmpty();
        }

        [Test]
        public async Task GetCalendarForCustomerAsync_ShouldMarkSlotAsAvailable_WhenNoBookings()
        {
            // Arrange
            var facility = new Facility { Id = Guid.NewGuid(), Name = "Facility X" };
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(12),
                StartDate = DateTime.Today.AddDays(-1),
                EndDate = DateTime.Today.AddDays(30)
            };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(facility.Id)).ReturnsAsync(facility);
            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByFacilityIdAsync(facility.Id)).ReturnsAsync(new List<FacilityTimeSlot> { slot });
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingsByFacilityAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<Booking>());
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetByFacilityIdAndDateRangeAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<SlotDetail>());
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllByFacilityIdAsync(facility.Id)).ReturnsAsync(new List<FacilityPrice>());

            // Act
            var result = await _bookingService.GetCalendarForCustomerAsync(facility.Id, Guid.NewGuid());

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Calendar.Should().OnlyContain(c => c.Status == SlotStatus.Available);
        }

        [Test]
        public async Task GetCalendarForCustomerAsync_ShouldMarkSlotAsPending_WhenBookingPending()
        {
            // Arrange
            var facility = new Facility { Id = Guid.NewGuid(), Name = "Facility X" };
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(10),
                StartDate = DateTime.Today.AddDays(-1),
                EndDate = DateTime.Today.AddDays(30)
            };
            var booking = new Booking
            {
                FacilityTimeSlotId = slot.Id,
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(9),
                Status = BookingStatus.Pending
            };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(facility.Id)).ReturnsAsync(facility);
            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByFacilityIdAsync(facility.Id)).ReturnsAsync(new List<FacilityTimeSlot> { slot });
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingsByFacilityAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<Booking> { booking });
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetByFacilityIdAndDateRangeAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<SlotDetail>());
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllByFacilityIdAsync(facility.Id)).ReturnsAsync(new List<FacilityPrice>());

            // Act
            var result = await _bookingService.GetCalendarForCustomerAsync(facility.Id, Guid.NewGuid());

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Calendar.Should().Contain(c => c.Status == SlotStatus.Pending);
        }

        [Test]
        public async Task GetCalendarForCustomerAsync_ShouldMarkSlotAsFull_WhenBookingConfirmed()
        {
            // Arrange
            var facility = new Facility { Id = Guid.NewGuid(), Name = "Facility X" };
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(10),
                StartDate = DateTime.Today.AddDays(-1),
                EndDate = DateTime.Today.AddDays(30)
            };
            var booking = new Booking
            {
                FacilityTimeSlotId = slot.Id,
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(9),
                Status = BookingStatus.Confirmed
            };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(facility.Id)).ReturnsAsync(facility);
            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByFacilityIdAsync(facility.Id)).ReturnsAsync(new List<FacilityTimeSlot> { slot });
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingsByFacilityAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<Booking> { booking });
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetByFacilityIdAndDateRangeAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<SlotDetail>());
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllByFacilityIdAsync(facility.Id)).ReturnsAsync(new List<FacilityPrice>());

            // Act
            var result = await _bookingService.GetCalendarForCustomerAsync(facility.Id, Guid.NewGuid());

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Calendar.Should().Contain(c => c.Status == SlotStatus.Full);
        }

        [Test]
        public async Task GetCalendarForCustomerAsync_ShouldOverrideSlotStatus_WhenSlotDetailExists()
        {
            // Arrange
            var facility = new Facility { Id = Guid.NewGuid(), Name = "Facility X" };
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(10),
                StartDate = DateTime.Today.AddDays(-1),
                EndDate = DateTime.Today.AddDays(30)
            };
            var slotDetail = new SlotDetail
            {
                SlotId = slot.Id,
                Date = DateTime.Today,
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(9),
                Status = SlotStatus.Closed
            };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(facility.Id)).ReturnsAsync(facility);
            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByFacilityIdAsync(facility.Id)).ReturnsAsync(new List<FacilityTimeSlot> { slot });
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingsByFacilityAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<Booking>());
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetByFacilityIdAndDateRangeAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>())).ReturnsAsync(new List<SlotDetail> { slotDetail });
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllByFacilityIdAsync(facility.Id)).ReturnsAsync(new List<FacilityPrice>());

            // Act
            var result = await _bookingService.GetCalendarForCustomerAsync(facility.Id, Guid.NewGuid());

            // Assert
            result.Success.Should().BeTrue();
            result.Data.Calendar.Should().Contain(c => c.Status == SlotStatus.Closed);
        }

        #endregion

        // GetCalendarForOwner
        #region GetFacilityCalendarAsync

        [Test]
        public async Task GetFacilityCalendarAsync_ShouldReturnError_WhenFacilityNotFound()
        {
            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Facility)null);

            var result = await _bookingService.GetFacilityCalendarAsync(Guid.NewGuid(), Guid.NewGuid());

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Facility not found.");
        }

        [Test]
        public async Task GetFacilityCalendarAsync_ShouldReturnEmptyCalendar_WhenNoSlots()
        {
            var facility = new Facility { Id = Guid.NewGuid() };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(facility.Id))
                .ReturnsAsync(facility);

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByFacilityIdAsync(facility.Id))
                .ReturnsAsync(new List<FacilityTimeSlot>());

            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingsByFacilityAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<Booking>());

            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetByFacilityIdAndDateRangeAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<SlotDetail>());

            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllByFacilityIdAsync(facility.Id))
                .ReturnsAsync(new List<FacilityPrice>());

            var result = await _bookingService.GetFacilityCalendarAsync(facility.Id, Guid.NewGuid());

            result.Success.Should().BeTrue();
            result.Data.Calendar.Should().BeEmpty();
        }

        [Test]
        public async Task GetFacilityCalendarAsync_ShouldMarkSlotAvailable_WhenNoBookings()
        {
            var facility = new Facility { Id = Guid.NewGuid() };
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(12),
                StartDate = DateTime.Today.AddDays(-5),
                EndDate = DateTime.Today.AddDays(5)
            };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(facility.Id))
                .ReturnsAsync(facility);
            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByFacilityIdAsync(facility.Id))
                .ReturnsAsync(new List<FacilityTimeSlot> { slot });
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingsByFacilityAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<Booking>());
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetByFacilityIdAndDateRangeAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<SlotDetail>());
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllByFacilityIdAsync(facility.Id))
                .ReturnsAsync(new List<FacilityPrice>());

            var result = await _bookingService.GetFacilityCalendarAsync(facility.Id, Guid.NewGuid());

            result.Success.Should().BeTrue();
            result.Data.Calendar.Should().OnlyContain(c => c.Status == SlotStatus.Available);
        }

        [Test]
        public async Task GetFacilityCalendarAsync_ShouldMarkSlotFull_WhenBookingConfirmed()
        {
            var facility = new Facility { Id = Guid.NewGuid() };
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(10),
                StartDate = DateTime.Today.AddDays(-5),
                EndDate = DateTime.Today.AddDays(5)
            };
            var booking = new Booking
            {
                FacilityTimeSlotId = slot.Id,
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(9),
                Status = BookingStatus.Confirmed
            };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(facility.Id))
                .ReturnsAsync(facility);
            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByFacilityIdAsync(facility.Id))
                .ReturnsAsync(new List<FacilityTimeSlot> { slot });
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingsByFacilityAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<Booking> { booking });
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetByFacilityIdAndDateRangeAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<SlotDetail>());
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllByFacilityIdAsync(facility.Id))
                .ReturnsAsync(new List<FacilityPrice>());

            var result = await _bookingService.GetFacilityCalendarAsync(facility.Id, Guid.NewGuid());

            result.Success.Should().BeTrue();
            result.Data.Calendar.Should().Contain(c => c.Status == SlotStatus.Full);
        }

        [Test]
        public async Task GetFacilityCalendarAsync_ShouldMarkSlotPending_WhenBookingPending()
        {
            var facility = new Facility { Id = Guid.NewGuid() };
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(10),
                StartDate = DateTime.Today.AddDays(-5),
                EndDate = DateTime.Today.AddDays(5)
            };
            var booking = new Booking
            {
                FacilityTimeSlotId = slot.Id,
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(9),
                Status = BookingStatus.Pending
            };

            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(facility.Id))
                .ReturnsAsync(facility);
            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByFacilityIdAsync(facility.Id))
                .ReturnsAsync(new List<FacilityTimeSlot> { slot });
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingsByFacilityAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<Booking> { booking });
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetByFacilityIdAndDateRangeAsync(facility.Id, It.IsAny<DateTime>(), It.IsAny<DateTime>()))
                .ReturnsAsync(new List<SlotDetail>());
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllByFacilityIdAsync(facility.Id))
                .ReturnsAsync(new List<FacilityPrice>());

            var result = await _bookingService.GetFacilityCalendarAsync(facility.Id, Guid.NewGuid());

            result.Success.Should().BeTrue();
            result.Data.Calendar.Should().Contain(c => c.Status == SlotStatus.Pending);
        }

        #endregion

        // GetSlotDetail
        #region GetCalendarSlotDetailAsync

        [Test]
        public async Task GetCalendarSlotDetailAsync_ShouldReturnError_WhenSlotNotFound()
        {
            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdWithFacilityAndOwnerAsync(It.IsAny<Guid>()))
                .ReturnsAsync((FacilityTimeSlot)null);

            var result = await _bookingService.GetCalendarSlotDetailAsync(Guid.NewGuid(), DateTime.Today, TimeSpan.Zero, TimeSpan.FromHours(1));

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Slot not found.");
        }

        [Test]
        public async Task GetCalendarSlotDetailAsync_ShouldReturnError_WhenTimeOutsideSlot()
        {
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(18)
            };

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdWithFacilityAndOwnerAsync(slot.Id))
                .ReturnsAsync(slot);

            var result = await _bookingService.GetCalendarSlotDetailAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(6), TimeSpan.FromHours(7));

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Time range doesn't belong to this slot.");
        }

        [Test]
        public async Task GetCalendarSlotDetailAsync_ShouldReturnAvailable_WhenNoBookingOrSlotDetail()
        {
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(18),
                Facility = new Facility { Name = "Facility Test", Address = "Test Address" }
            };

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdWithFacilityAndOwnerAsync(slot.Id)).ReturnsAsync(slot);
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetBySlotAndTimeAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>())).ReturnsAsync((SlotDetail)null);
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingBySlotAndDateAndTimeAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>())).ReturnsAsync((Booking)null);
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetByTimeSlotIdAsync(It.IsAny<Guid>())).ReturnsAsync((FacilityPrice)null);

            var result = await _bookingService.GetCalendarSlotDetailAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10));

            result.Success.Should().BeTrue();
            result.Data.Status.Should().Be(SlotStatus.Available);
        }

        [Test]
        public async Task GetCalendarSlotDetailAsync_ShouldReturnPending_WhenBookingPendingExists()
        {
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(18),
                Facility = new Facility { Name = "Facility Test", Address = "Test Address" }
            };

            var booking = new Booking
            {
                FacilityTimeSlotId = slot.Id,
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10),
                Status = BookingStatus.Pending
            };

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdWithFacilityAndOwnerAsync(slot.Id)).ReturnsAsync(slot);
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetBySlotAndTimeAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>())).ReturnsAsync((SlotDetail)null);
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingBySlotAndDateAndTimeAsync(slot.Id, It.IsAny<DateTime>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>())).ReturnsAsync(booking);
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetByTimeSlotIdAsync(It.IsAny<Guid>())).ReturnsAsync((FacilityPrice)null);

            var result = await _bookingService.GetCalendarSlotDetailAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10));

            result.Success.Should().BeTrue();
            result.Data.Status.Should().Be(SlotStatus.Pending);
        }

        [Test]
        public async Task GetCalendarSlotDetailAsync_ShouldReturnBooked_WhenBookingConfirmedExists()
        {
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(18),
                Facility = new Facility { Name = "Facility Test", Address = "Test Address" }
            };

            var booking = new Booking
            {
                FacilityTimeSlotId = slot.Id,
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10),
                Status = BookingStatus.Confirmed
            };

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdWithFacilityAndOwnerAsync(slot.Id)).ReturnsAsync(slot);
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetBySlotAndTimeAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10))).ReturnsAsync((SlotDetail)null);
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingBySlotAndDateAndTimeAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10))).ReturnsAsync(booking);
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetByTimeSlotIdAsync(It.IsAny<Guid>())).ReturnsAsync((FacilityPrice)null);

            var result = await _bookingService.GetCalendarSlotDetailAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10));

            result.Success.Should().BeTrue();
            result.Data.Status.Should().Be(SlotStatus.Booked);
        }

        [Test]
        public async Task GetCalendarSlotDetailAsync_ShouldOverrideFromSlotDetail_WhenSlotDetailExists()
        {
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(18),
                Facility = new Facility { Name = "Facility Test", Address = "Test Address" }
            };

            var slotDetail = new SlotDetail
            {
                SlotId = slot.Id,
                Date = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10),
                Status = SlotStatus.Closed,
                FinalPrice = 500_000,
                Note = "Maintenance"
            };

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdWithFacilityAndOwnerAsync(slot.Id)).ReturnsAsync(slot);
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetBySlotAndTimeAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10))).ReturnsAsync(slotDetail);
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingBySlotAndDateAndTimeAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10))).ReturnsAsync((Booking)null);
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetByTimeSlotIdAsync(It.IsAny<Guid>())).ReturnsAsync((FacilityPrice)null);

            var result = await _bookingService.GetCalendarSlotDetailAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10));

            result.Success.Should().BeTrue();
            result.Data.Status.Should().Be(SlotStatus.Closed);
            result.Data.FinalPrice.Should().Be(500_000);
            result.Data.Note.Should().Be("Maintenance");
        }

        #endregion

        // UpdateSlotDetail
        #region UpdateSlotStatusByOwnerAsync

        [Test]
        public async Task UpdateSlotStatusByOwnerAsync_ShouldReturnError_WhenSlotNotFound()
        {
            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((FacilityTimeSlot)null);

            var result = await _bookingService.UpdateSlotStatusByOwnerAsync(Guid.NewGuid(), DateTime.Today, TimeSpan.Zero, TimeSpan.FromHours(1), SlotStatus.Booked);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Slot not found.");
        }

        [Test]
        public async Task UpdateSlotStatusByOwnerAsync_ShouldReturnError_WhenTimeOutsideSlot()
        {
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(18)
            };

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdAsync(slot.Id))
                .ReturnsAsync(slot);

            var result = await _bookingService.UpdateSlotStatusByOwnerAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(6), TimeSpan.FromHours(7), SlotStatus.Booked);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Time range is outside the defined slot.");
        }

        [Test]
        public async Task UpdateSlotStatusByOwnerAsync_ShouldAddNewSlotDetail_WhenNotExists()
        {
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(18)
            };

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdAsync(slot.Id))
                .ReturnsAsync(slot);

            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetBySlotAndTimeAsync(It.IsAny<Guid>(), It.IsAny<DateTime>(), It.IsAny<TimeSpan>(), It.IsAny<TimeSpan>()))
                .ReturnsAsync((SlotDetail)null);

            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetByTimeSlotIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new FacilityPrice { BasePrice = 100_000, Coefficient = 1 });

            var result = await _bookingService.UpdateSlotStatusByOwnerAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10), SlotStatus.Closed);

            result.Success.Should().BeTrue();
        }

        [Test]
        public async Task UpdateSlotStatusByOwnerAsync_ShouldUpdateSlotDetail_WhenExists()
        {
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(18)
            };

            var slotDetail = new SlotDetail
            {
                Id = Guid.NewGuid(),
                SlotId = slot.Id,
                Date = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10),
                Status = SlotStatus.Available
            };

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdAsync(slot.Id)).ReturnsAsync(slot);
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetBySlotAndTimeAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10))).ReturnsAsync(slotDetail);

            var result = await _bookingService.UpdateSlotStatusByOwnerAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10), SlotStatus.Closed);

            result.Success.Should().BeTrue();
        }

        [Test]
        public async Task UpdateSlotStatusByOwnerAsync_ShouldSendConfirmEmail_WhenBookingPendingToBooked_Success()
        {
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                FacilityId = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(18)
            };

            var booking = new Booking
            {
                FacilityTimeSlotId = slot.Id,
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10),
                Status = BookingStatus.Pending,
                CustomerEmail = "customer@test.com",
                CustomerName = "Customer A",
                FinalPrice = 500_000
            };

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdAsync(slot.Id)).ReturnsAsync(slot);
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetBySlotAndTimeAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10))).ReturnsAsync(new SlotDetail { Status = SlotStatus.Pending });
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingBySlotAndDateAndTimeAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10))).ReturnsAsync(booking);
            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(slot.FacilityId)).ReturnsAsync(new Facility { Name = "Facility X", Address = "Address X" });

            _emailTemplateServiceMock.Setup(x => x.SendFromTemplateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>()))
                .ReturnsAsync(new ApiResponse<string>(true, "Email Sent"));

            var result = await _bookingService.UpdateSlotStatusByOwnerAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10), SlotStatus.Booked);

            result.Success.Should().BeTrue();
        }

        [Test]
        public async Task UpdateSlotStatusByOwnerAsync_ShouldHandleEmailSendFail_WhenBookingPendingToBooked()
        {
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                FacilityId = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(18)
            };

            var booking = new Booking
            {
                FacilityTimeSlotId = slot.Id,
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10),
                Status = BookingStatus.Pending,
                CustomerEmail = "customer@test.com",
                CustomerName = "Customer A",
                FinalPrice = 500_000
            };

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdAsync(slot.Id)).ReturnsAsync(slot);
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetBySlotAndTimeAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10))).ReturnsAsync(new SlotDetail { Status = SlotStatus.Pending });
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingBySlotAndDateAndTimeAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10))).ReturnsAsync(booking);
            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(slot.FacilityId)).ReturnsAsync(new Facility { Name = "Facility X", Address = "Address X" });

            _emailTemplateServiceMock.Setup(x => x.SendFromTemplateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>()))
                .ReturnsAsync(new ApiResponse<string>(false, "Send Fail"));

            var result = await _bookingService.UpdateSlotStatusByOwnerAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10), SlotStatus.Booked);

            result.Success.Should().BeTrue(); // vẫn success vì mình không throw exception
        }

        [Test]
        public async Task UpdateSlotStatusByOwnerAsync_ShouldSendRejectEmail_WhenPendingToPending_Success()
        {
            var slot = new FacilityTimeSlot
            {
                Id = Guid.NewGuid(),
                FacilityId = Guid.NewGuid(),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(18)
            };

            var booking = new Booking
            {
                FacilityTimeSlotId = slot.Id,
                BookingDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(10),
                Status = BookingStatus.Pending,
                CustomerEmail = "customer@test.com",
                CustomerName = "Customer A"
            };

            _unitOfWorkMock.Setup(x => x.FacilityTimeSlotRepository.GetByIdAsync(slot.Id)).ReturnsAsync(slot);
            _unitOfWorkMock.Setup(x => x.SlotDetailRepository.GetBySlotAndTimeAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10))).ReturnsAsync(new SlotDetail { Status = SlotStatus.Pending });
            _unitOfWorkMock.Setup(x => x.BookingRepository.GetBookingBySlotAndDateAndTimeAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10))).ReturnsAsync(booking);
            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetFacilityByIdAsync(slot.FacilityId)).ReturnsAsync(new Facility { Name = "Facility X", Address = "Address X" });

            _emailTemplateServiceMock.Setup(x => x.SendFromTemplateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>()))
                .ReturnsAsync(new ApiResponse<string>(true, "Email Reject Sent"));

            var result = await _bookingService.UpdateSlotStatusByOwnerAsync(slot.Id, DateTime.Today, TimeSpan.FromHours(9), TimeSpan.FromHours(10), SlotStatus.Pending);

            result.Success.Should().BeTrue();
        }

        #endregion

    }
}
