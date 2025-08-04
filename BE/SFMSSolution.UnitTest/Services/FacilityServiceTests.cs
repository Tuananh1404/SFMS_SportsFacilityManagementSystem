using AutoMapper;
using Moq;
using SFMSSolution.Application.DataTransferObjects.Facility;
using SFMSSolution.Application.DataTransferObjects.Facility.Request;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.UnitTest.Services
{
    [TestFixture]
    public class FacilityServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IMapper> _mapperMock;
        private FacilityService _facilityService;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            _facilityService = new FacilityService(_unitOfWorkMock.Object, _mapperMock.Object);
        }

        [Test]
        public async Task GetFacilityAsync_ValidId_ReturnsMappedFacilityDto()
        {
            // Arrange
            var facilityId = Guid.NewGuid();
            var facilityEntity = new Facility { Id = facilityId, Name = "Test Facility" };
            var facilityDto = new FacilityDto { Id = facilityId, Name = "Test Facility" };

            _unitOfWorkMock.Setup(u => u.FacilityRepository.GetFacilityByIdAsync(facilityId))
                .ReturnsAsync(facilityEntity);
            _mapperMock.Setup(m => m.Map<FacilityDto>(facilityEntity))
                .Returns(facilityDto);

            // Act
            var result = await _facilityService.GetFacilityAsync(facilityId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(facilityDto.Id));
            Assert.That(result.Name, Is.EqualTo(facilityDto.Name));
        }

        [Test]
        public async Task GetFacilityAsync_ReturnsFacilityDto_WhenFacilityExists()
        {
            // Arrange
            var facilityId = Guid.NewGuid();
            var facility = new Facility { Id = facilityId, Name = "Test Facility" };
            var facilityDto = new FacilityDto { Id = facilityId, Name = "Test Facility" };

            _unitOfWorkMock.Setup(u => u.FacilityRepository.GetFacilityByIdAsync(facilityId))
                .ReturnsAsync(facility);
            _mapperMock.Setup(m => m.Map<FacilityDto>(facility)).Returns(facilityDto);

            // Act
            var result = await _facilityService.GetFacilityAsync(facilityId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(facilityId));
            Assert.That(result.Name, Is.EqualTo("Test Facility"));
        }

        [Test]
        public async Task CreateFacilityAsync_ShouldMapDtoAndCallRepository()
        {
            // Arrange
            var request = new FacilityCreateRequestDto
            {
                Name = "Sân Bóng A",
                Description = "Sân mini 5 người",
                Address = "Thôn 3, Thạch Hòa",
                ImageUrl = "https://cdn.example.com/image.jpg",
                FacilityType = "Bóng đá",
                Status = FacilityStatus.Available
            };

            var ownerId = Guid.NewGuid();
            var mappedFacility = new Facility
            {
                Name = request.Name,
                Description = request.Description,
                Address = request.Address,
                ImageUrl = request.ImageUrl,
                FacilityType = request.FacilityType,
                Status = request.Status,
            };

            _mapperMock
                .Setup(m => m.Map<Facility>(It.IsAny<FacilityCreateRequestDto>()))
                .Returns(mappedFacility);

            // Act
            var result = await _facilityService.CreateFacilityAsync(request, ownerId);

            // Assert
            _unitOfWorkMock.Verify(u => u.FacilityRepository.AddAsync(It.Is<Facility>(f =>
                f.Name == request.Name &&
                f.Address == request.Address &&
                f.FacilityType == request.FacilityType &&
                f.OwnerId == ownerId
            )), Times.Once);

            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);
            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Is.EqualTo("Facility created successfully."));
        }

        #region GetFacilityAsync

        [Test]
        public async Task GetFacilityAsync_FacilityNotFound_ReturnsNull()
        {
            // Arrange
            var facilityId = Guid.NewGuid();
            _unitOfWorkMock.Setup(u => u.FacilityRepository.GetFacilityByIdAsync(facilityId))
                .ReturnsAsync((Facility)null);

            // Act
            var result = await _facilityService.GetFacilityAsync(facilityId);

            // Assert
            Assert.That(result, Is.Null);
        }

        #endregion

        #region CreateFacilityAsync

        [Test]
        public async Task CreateFacilityAsync_ShouldAssignOwnerId()
        {
            // Arrange
            var request = new FacilityCreateRequestDto
            {
                Name = "Facility A",
                FacilityType = "Football",
            };
            var ownerId = Guid.NewGuid();
            var mappedFacility = new Facility { Name = "Facility A", FacilityType = "Football" };

            _mapperMock.Setup(m => m.Map<Facility>(It.IsAny<FacilityCreateRequestDto>()))
                .Returns(mappedFacility);

            // Act
            var result = await _facilityService.CreateFacilityAsync(request, ownerId);

            // Assert
            _unitOfWorkMock.Verify(u => u.FacilityRepository.AddAsync(It.Is<Facility>(f => f.OwnerId == ownerId)), Times.Once);
        }

        [Test]
        public async Task CreateFacilityAsync_ShouldThrowException_WhenRepositoryFails()
        {
            // Arrange
            var request = new FacilityCreateRequestDto { Name = "Test" };
            _mapperMock.Setup(m => m.Map<Facility>(It.IsAny<FacilityCreateRequestDto>()))
                .Returns(new Facility { Name = "Test" });

            _unitOfWorkMock.Setup(u => u.FacilityRepository.AddAsync(It.IsAny<Facility>()))
                .ThrowsAsync(new Exception("DB error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(async () => await _facilityService.CreateFacilityAsync(request, Guid.NewGuid()));
        }

        #endregion

        #region UpdateFacilityAsync

        [Test]
        public async Task UpdateFacilityAsync_ShouldUpdateFacility_WhenFacilityExists()
        {
            // Arrange
            var facilityId = Guid.NewGuid();
            var facility = new Facility { Id = facilityId };
            var request = new FacilityUpdateRequestDto
            {
                Id = facilityId,
                Name = "Updated Name",
                Address = "Updated Address",
                FacilityType = "Tennis"
            };

            _unitOfWorkMock.Setup(u => u.FacilityRepository.GetFacilityByIdAsync(facilityId))
                .ReturnsAsync(facility);

            // Act
            var result = await _facilityService.UpdateFacilityAsync(request);

            // Assert
            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Is.EqualTo("Facility updated successfully."));
            Assert.That(facility.Name, Is.EqualTo(request.Name));
            Assert.That(facility.Address, Is.EqualTo(request.Address));
            Assert.That(facility.FacilityType, Is.EqualTo(request.FacilityType));
        }

        [Test]
        public async Task UpdateFacilityAsync_ShouldReturnError_WhenFacilityNotFound()
        {
            // Arrange
            var request = new FacilityUpdateRequestDto { Id = Guid.NewGuid() };
            _unitOfWorkMock.Setup(u => u.FacilityRepository.GetFacilityByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Facility)null);

            // Act
            var result = await _facilityService.UpdateFacilityAsync(request);

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.Message, Is.EqualTo("Facility not found."));
        }

        #endregion

        #region DeleteFacilityAsync

        [Test]
        public async Task DeleteFacilityAsync_ShouldDeleteFacility_WhenFacilityExists()
        {
            // Arrange
            var facilityId = Guid.NewGuid();
            var facility = new Facility { Id = facilityId };

            _unitOfWorkMock.Setup(u => u.FacilityRepository.GetByIdAsync(facilityId))
                .ReturnsAsync(facility);

            // Act
            var result = await _facilityService.DeleteFacilityAsync(facilityId);

            // Assert
            Assert.That(result.Success, Is.True);
            Assert.That(result.Message, Is.EqualTo("Facility deleted successfully."));
            _unitOfWorkMock.Verify(u => u.FacilityRepository.DeleteAsync(facilityId), Times.Once);
            _unitOfWorkMock.Verify(u => u.CompleteAsync(), Times.Once);
        }

        [Test]
        public async Task DeleteFacilityAsync_ShouldReturnError_WhenFacilityNotFound()
        {
            // Arrange
            _unitOfWorkMock.Setup(u => u.FacilityRepository.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Facility)null);

            // Act
            var result = await _facilityService.DeleteFacilityAsync(Guid.NewGuid());

            // Assert
            Assert.That(result.Success, Is.False);
            Assert.That(result.Message, Is.EqualTo("Facility not found."));
        }

        #endregion

    }
}

