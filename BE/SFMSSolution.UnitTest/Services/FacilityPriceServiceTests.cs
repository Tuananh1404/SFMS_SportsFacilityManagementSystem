using AutoMapper;
using FluentAssertions;
using Moq;
using SFMSSolution.Application.DataTransferObjects.FacilityPrice.Request;
using SFMSSolution.Application.Services;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;

namespace SFMSSolution.UnitTest.Services
{
    [TestFixture]
    public class FacilityPriceServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IMapper> _mapperMock;
        private FacilityPriceService _facilityPriceService;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();

            _facilityPriceService = new FacilityPriceService(
                _unitOfWorkMock.Object,
                _mapperMock.Object
            );
        }
        // #region CreatePriceAsync
        #region CreatePriceAsync

        [Test]
        public async Task CreatePriceAsync_ShouldReturnError_WhenFacilityNotFound()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Facility)null);

            var request = new FacilityPriceCreateRequestDto
            {
                FacilityId = Guid.NewGuid(),
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(10),
                BasePrice = 100_000,
                Coefficient = 1.2M
            };

            // Act
            var result = await _facilityPriceService.CreatePriceAsync(request);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Facility not found.");
        }

        [Test]
        public async Task CreatePriceAsync_ShouldReturnError_WhenStartDateAfterEndDate()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new Facility());

            var request = new FacilityPriceCreateRequestDto
            {
                FacilityId = Guid.NewGuid(),
                StartDate = DateTime.Today.AddDays(2),
                EndDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(10),
                BasePrice = 100_000,
                Coefficient = 1.2M
            };

            // Act
            var result = await _facilityPriceService.CreatePriceAsync(request);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("StartDate cannot be after EndDate.");
        }

        [Test]
        public async Task CreatePriceAsync_ShouldReturnError_WhenStartTimeAfterEndTime()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new Facility());

            var request = new FacilityPriceCreateRequestDto
            {
                FacilityId = Guid.NewGuid(),
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                StartTime = TimeSpan.FromHours(10),
                EndTime = TimeSpan.FromHours(8),
                BasePrice = 100_000,
                Coefficient = 1.2M
            };

            // Act
            var result = await _facilityPriceService.CreatePriceAsync(request);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("StartTime must be before EndTime.");
        }

        [Test]
        public async Task CreatePriceAsync_ShouldCreateSlotAndPriceSuccessfully()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync(new Facility());

            var request = new FacilityPriceCreateRequestDto
            {
                FacilityId = Guid.NewGuid(),
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(10),
                BasePrice = 100_000,
                Coefficient = 1.5M,
                PriceImageUrl = "test-image.png"
            };

            // Act
            var result = await _facilityPriceService.CreatePriceAsync(request);

            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Be("Created a time slot and assigned price successfully.");

            _unitOfWorkMock.Verify(x => x.FacilityTimeSlotRepository.AddAsync(It.IsAny<FacilityTimeSlot>()), Times.Once);
            _unitOfWorkMock.Verify(x => x.FacilityPriceRepository.AddAsync(It.Is<FacilityPrice>(p =>
                p.BasePrice == 100_000 &&
                p.Coefficient == 1.5M &&
                p.FinalPrice == 150_000
            )), Times.Once);
        }

        [Test]
        public async Task CreatePriceAsync_ShouldCalculateCorrectFinalPrice()
        {
            // Arrange
            var facility = new Facility { Id = Guid.NewGuid() };
            _unitOfWorkMock.Setup(x => x.FacilityRepository.GetByIdAsync(facility.Id))
                .ReturnsAsync(facility);

            var request = new FacilityPriceCreateRequestDto
            {
                FacilityId = facility.Id,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                StartTime = TimeSpan.FromHours(7),
                EndTime = TimeSpan.FromHours(9),
                BasePrice = 200_000,
                Coefficient = 1.25M,
                PriceImageUrl = "price.jpg"
            };

            // Act
            await _facilityPriceService.CreatePriceAsync(request);

            // Assert
            _unitOfWorkMock.Verify(x => x.FacilityPriceRepository.AddAsync(It.Is<FacilityPrice>(fp =>
                fp.FinalPrice == 250_000m
            )), Times.Once);
        }

        #endregion

        // #region UpdatePriceAsync
        #region UpdatePriceAsync

        [Test]
        public async Task UpdatePriceAsync_ShouldReturnError_WhenStartDateAfterEndDate()
        {
            // Arrange
            var request = new FacilityPriceUpdateRequestDto
            {
                Id = Guid.NewGuid(),
                StartDate = DateTime.Today.AddDays(2),
                EndDate = DateTime.Today,
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(10),
                BasePrice = 100_000M,
                Coefficient = 1.2M
            };

            // Act
            var result = await _facilityPriceService.UpdatePriceAsync(request);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("StartDate cannot be after EndDate.");
        }

        [Test]
        public async Task UpdatePriceAsync_ShouldReturnError_WhenStartTimeAfterEndTime()
        {
            // Arrange
            var request = new FacilityPriceUpdateRequestDto
            {
                Id = Guid.NewGuid(),
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                StartTime = TimeSpan.FromHours(18),
                EndTime = TimeSpan.FromHours(8),
                BasePrice = 100_000M,
                Coefficient = 1.2M
            };

            // Act
            var result = await _facilityPriceService.UpdatePriceAsync(request);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("StartTime must be before EndTime.");
        }

        [Test]
        public async Task UpdatePriceAsync_ShouldReturnError_WhenFacilityPriceNotFound()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetByIdWithTimeSlotAsync(It.IsAny<Guid>()))
                .ReturnsAsync((FacilityPrice)null);

            var request = new FacilityPriceUpdateRequestDto
            {
                Id = Guid.NewGuid(),
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(1),
                StartTime = TimeSpan.FromHours(8),
                EndTime = TimeSpan.FromHours(10),
                BasePrice = 100_000M,
                Coefficient = 1.2M
            };

            // Act
            var result = await _facilityPriceService.UpdatePriceAsync(request);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("Facility price not found.");
        }

        [Test]
        public async Task UpdatePriceAsync_ShouldUpdateFacilityPriceAndSlot_WhenValid()
        {
            // Arrange
            var entity = new FacilityPrice
            {
                Id = Guid.NewGuid(),
                BasePrice = 90_000M,
                Coefficient = 1M,
                FacilityTimeSlot = new FacilityTimeSlot
                {
                    StartDate = DateTime.Today,
                    EndDate = DateTime.Today.AddDays(10),
                    StartTime = TimeSpan.FromHours(8),
                    EndTime = TimeSpan.FromHours(18)
                }
            };

            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetByIdWithTimeSlotAsync(entity.Id))
                .ReturnsAsync(entity);

            var request = new FacilityPriceUpdateRequestDto
            {
                Id = entity.Id,
                BasePrice = 120_000M,
                Coefficient = 1.5M,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(5),
                StartTime = TimeSpan.FromHours(9),
                EndTime = TimeSpan.FromHours(11),
                PriceImageUrl = "updated-image.png"
            };

            // Act
            var result = await _facilityPriceService.UpdatePriceAsync(request);

            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Be("Facility price updated successfully.");

            entity.BasePrice.Should().Be(120_000M);
            entity.Coefficient.Should().Be(1.5M);
            entity.FinalPrice.Should().Be(180_000M); // 120_000 * 1.5
            entity.ImageUrl.Should().Be("updated-image.png");
            entity.FacilityTimeSlot.StartTime.Should().Be(TimeSpan.FromHours(9));
            entity.FacilityTimeSlot.EndTime.Should().Be(TimeSpan.FromHours(11));
        }

        [Test]
        public async Task UpdatePriceAsync_ShouldCalculateFinalPriceCorrectly()
        {
            // Arrange
            var entity = new FacilityPrice
            {
                Id = Guid.NewGuid(),
                BasePrice = 80_000M,
                Coefficient = 1M,
                FacilityTimeSlot = new FacilityTimeSlot()
            };

            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetByIdWithTimeSlotAsync(entity.Id))
                .ReturnsAsync(entity);

            var request = new FacilityPriceUpdateRequestDto
            {
                Id = entity.Id,
                BasePrice = 100_000M,
                Coefficient = 2M,
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddDays(3),
                StartTime = TimeSpan.FromHours(7),
                EndTime = TimeSpan.FromHours(9),
            };

            // Act
            var result = await _facilityPriceService.UpdatePriceAsync(request);

            // Assert
            entity.FinalPrice.Should().Be(200_000M);
        }

        #endregion

        // #region GetAllAsync
        #region GetAllAsync

        [Test]
        public async Task GetAllAsync_ShouldReturnAllPrices_WhenNoFilter()
        {
            // Arrange
            var prices = new List<FacilityPrice>
    {
        new FacilityPrice
        {
            Id = Guid.NewGuid(),
            Facility = new Facility { Name = "Sân A", ImageUrl = "img-a.png" },
            FacilityTimeSlot = new FacilityTimeSlot { StartTime = TimeSpan.FromHours(6), EndTime = TimeSpan.FromHours(8), StartDate = DateTime.Today, EndDate = DateTime.Today.AddDays(1) },
            BasePrice = 100_000M,
            Coefficient = 1.2M,
            FinalPrice = 120_000M
        }
    };

            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllWithTimeSlotAndFacilityAsync(1, 10))
                .ReturnsAsync((prices, 1));

            // Act
            var (result, total) = await _facilityPriceService.GetAllAsync(null, 1, 10);

            // Assert
            result.Should().HaveCount(1);
            total.Should().Be(1);
            result.First().FacilityName.Should().Be("Sân A");
        }

        [Test]
        public async Task GetAllAsync_ShouldFilterByFacilityName_WhenProvided()
        {
            // Arrange
            var prices = new List<FacilityPrice>
    {
        new FacilityPrice
        {
            Facility = new Facility { Name = "Sân A" },
            FacilityTimeSlot = new FacilityTimeSlot(),
            BasePrice = 100_000M,
            Coefficient = 1M,
            FinalPrice = 100_000M
        },
        new FacilityPrice
        {
            Facility = new Facility { Name = "Sân B" },
            FacilityTimeSlot = new FacilityTimeSlot(),
            BasePrice = 200_000M,
            Coefficient = 1.5M,
            FinalPrice = 300_000M
        }
    };

            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllWithTimeSlotAndFacilityAsync(1, 10))
                .ReturnsAsync((prices, 2));

            // Act
            var (result, total) = await _facilityPriceService.GetAllAsync("Sân A", 1, 10);

            // Assert
            result.Should().HaveCount(1);
            result.First().FacilityName.Should().Be("Sân A");
        }

        [Test]
        public async Task GetAllAsync_ShouldReturnEmpty_WhenNoPrices()
        {
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllWithTimeSlotAndFacilityAsync(1, 10))
                .ReturnsAsync((new List<FacilityPrice>(), 0));

            var (result, total) = await _facilityPriceService.GetAllAsync(null, 1, 10);

            result.Should().BeEmpty();
            total.Should().Be(0);
        }

        #endregion

        // #region GetByOwnerAsync
        #region GetByOwnerAsync

        [Test]
        public async Task GetByOwnerAsync_ShouldReturnPricesForOwner_WhenNoFilter()
        {
            var ownerId = Guid.NewGuid();

            var prices = new List<FacilityPrice>
    {
        new FacilityPrice
        {
            Facility = new Facility { OwnerId = ownerId, Name = "Sân A", ImageUrl = "img-a.png" },
            FacilityTimeSlot = new FacilityTimeSlot(),
            BasePrice = 100_000M,
            Coefficient = 1.2M,
            FinalPrice = 120_000M
        },
        new FacilityPrice
        {
            Facility = new Facility { OwnerId = Guid.NewGuid(), Name = "Sân khác" },
            FacilityTimeSlot = new FacilityTimeSlot(),
            BasePrice = 80_000M,
            Coefficient = 1.1M,
            FinalPrice = 88_000M
        }
    };

            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllWithTimeSlotAndFacilityAsync(1, 10))
                .ReturnsAsync((prices, 2));

            var (result, total) = await _facilityPriceService.GetByOwnerAsync(ownerId, null, 1, 10);

            result.Should().HaveCount(1);
            result.First().FacilityName.Should().Be("Sân A");
        }

        [Test]
        public async Task GetByOwnerAsync_ShouldFilterByName_IfProvided()
        {
            var ownerId = Guid.NewGuid();

            var prices = new List<FacilityPrice>
    {
        new FacilityPrice
        {
            Facility = new Facility { OwnerId = ownerId, Name = "Sân A" },
            FacilityTimeSlot = new FacilityTimeSlot(),
            BasePrice = 100_000M,
            Coefficient = 1.2M,
            FinalPrice = 120_000M
        },
        new FacilityPrice
        {
            Facility = new Facility { OwnerId = ownerId, Name = "Sân B" },
            FacilityTimeSlot = new FacilityTimeSlot(),
            BasePrice = 80_000M,
            Coefficient = 1M,
            FinalPrice = 80_000M
        }
    };

            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllWithTimeSlotAndFacilityAsync(1, 10))
                .ReturnsAsync((prices, 2));

            var (result, total) = await _facilityPriceService.GetByOwnerAsync(ownerId, "B", 1, 10);

            result.Should().HaveCount(1);
            result.First().FacilityName.Should().Contain("B");
        }

        [Test]
        public async Task GetByOwnerAsync_ShouldReturnEmpty_WhenNoMatchingData()
        {
            _unitOfWorkMock.Setup(x => x.FacilityPriceRepository.GetAllWithTimeSlotAndFacilityAsync(1, 10))
                .ReturnsAsync((new List<FacilityPrice>(), 0));

            var (result, total) = await _facilityPriceService.GetByOwnerAsync(Guid.NewGuid(), null, 1, 10);

            result.Should().BeEmpty();
            total.Should().Be(0);
        }

        #endregion

    }
}
