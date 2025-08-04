using AutoMapper;
using FluentAssertions;
using Moq;
using NUnit.Framework;
using SFMSSolution.Application.Services.FacilityStatistics;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
using SFMSSolution.Application.DataTransferObjects.OwnerStatisticsDto;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SFMSSolution.UnitTest.Services
{
    [TestFixture]
    public class StatisticsServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IMapper> _mapperMock;
        private StatisticsService _statisticsService;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _statisticsService = new StatisticsService(_unitOfWorkMock.Object, _mapperMock.Object);
        }

        // GetMonthlyRevenueAsync
        #region Simple Numeric Stats

        [Test]
        public async Task GetMonthlyRevenueAsync_ShouldReturnCorrectValue()
        {
            _unitOfWorkMock.Setup(x => x.StatisticsRepository.GetMonthlyRevenueAsync(It.IsAny<Guid>(), 4, 2025))
                .ReturnsAsync(2_500_000M);

            var result = await _statisticsService.GetMonthlyRevenueAsync(Guid.NewGuid(), 4, 2025);

            result.Success.Should().BeTrue();
            result.Data.Should().Be(2_500_000M);
        }

        [Test]
        public async Task GetMonthlyBookingCountAsync_ShouldReturnCorrectCount()
        {
            _unitOfWorkMock.Setup(x => x.StatisticsRepository.GetMonthlyBookingCountAsync(It.IsAny<Guid>(), 4, 2025))
                .ReturnsAsync(15);

            var result = await _statisticsService.GetMonthlyBookingCountAsync(Guid.NewGuid(), 4, 2025);

            result.Success.Should().BeTrue();
            result.Data.Should().Be(15);
        }

        [Test]
        public async Task GetTodayBookingCountAsync_ShouldReturnCorrectCount()
        {
            _unitOfWorkMock.Setup(x => x.StatisticsRepository.GetTodayBookingCountAsync(It.IsAny<Guid>(), It.IsAny<DateTime>()))
                .ReturnsAsync(3);

            var result = await _statisticsService.GetTodayBookingCountAsync(Guid.NewGuid());

            result.Success.Should().BeTrue();
            result.Data.Should().Be(3);
        }

        #endregion

        // GetMonthlyRevenueDetailAsync
        #region GetMonthlyRevenueDetailAsync

        [Test]
        public async Task GetMonthlyRevenueDetailAsync_ShouldReturnMappedData()
        {
            var ownerId = Guid.NewGuid();
            var mockBookingId = Guid.NewGuid();
            var mockSlotId = Guid.NewGuid();

            _unitOfWorkMock.Setup(x => x.StatisticsRepository.GetMonthlyRevenueDetailAsync(
                ownerId,
                It.IsAny<DateTime?>(),
                It.IsAny<DateTime?>(),
                It.IsAny<Guid?>(),
                It.IsAny<Guid?>(),
                It.IsAny<BookingStatus?>()
            )).ReturnsAsync(new List<Booking>
            {
        new Booking
        {
            Id = mockBookingId,
            BookingDate = new DateTime(2025, 4, 1),
            StartTime = TimeSpan.FromHours(8),
            EndTime = TimeSpan.FromHours(10),
            FinalPrice = 150_000M,
            Status = BookingStatus.Confirmed,
            Facility = new Facility { Name = "Sân A" },
            FacilityTimeSlotId = mockSlotId
        }
            });

            var result = await _statisticsService.GetMonthlyRevenueDetailAsync(ownerId, new RevenueFilterRequestDto());

            result.Success.Should().BeTrue();
            result.Data.Should().ContainSingle();
            result.Data[0].BookingId.Should().Be(mockBookingId);
            result.Data[0].Price.Should().Be(150_000M);
            result.Data[0].Status.Should().Be("Confirmed");
        }

        #endregion

    }
}
