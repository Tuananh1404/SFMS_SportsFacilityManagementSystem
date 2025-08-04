using AutoMapper;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Moq;
using SFMSSolution.Application.DataTransferObjects.User;
using SFMSSolution.Application.DataTransferObjects.User.Request;
using SFMSSolution.Application.Services.Admin;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Infrastructure.Implements.UnitOfWorks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.UnitTest.Services
{
    [TestFixture]
    public class UserServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock;
        private Mock<IMapper> _mapperMock;
        private Mock<UserManager<User>> _userManagerMock;
        private Mock<RoleManager<IdentityRole<Guid>>> _roleManagerMock;
        private Mock<IHttpContextAccessor> _httpContextAccessorMock;
        private UserService _userService;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _mapperMock = new Mock<IMapper>();
            var store = new Mock<IUserStore<User>>();
            _userManagerMock = new Mock<UserManager<User>>(store.Object, null, null, null, null, null, null, null, null);

            var roleStore = new Mock<IRoleStore<IdentityRole<Guid>>>();
            _roleManagerMock = new Mock<RoleManager<IdentityRole<Guid>>>(roleStore.Object, null, null, null, null);

            _httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            _userService = new UserService(
                _unitOfWorkMock.Object,
                _mapperMock.Object,
                _userManagerMock.Object,
                _roleManagerMock.Object,
                _httpContextAccessorMock.Object
            );
        }

        [Test]
        public async Task ChangePasswordAsync_ReturnsError_WhenUserIsNotAuthenticated()
        {
            // Arrange
            _httpContextAccessorMock.Setup(x => x.HttpContext!.User!.FindFirst("sub"))
                .Returns((Claim)null); // Not logged in

            var request = new ChangePasswordRequestDto
            {
                OldPassword = "old",
                NewPassword = "new",
                ConfirmedPassword = "new"
            };

            // Act
            var result = await _userService.ChangePasswordAsync(request);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("User is not authenticated.");
        }

        [Test]
        public async Task ChangePasswordAsync_ReturnsError_WhenUserNotFound()
        {
            // Arrange
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim("sub", "user-id")
            }));

            _httpContextAccessorMock.Setup(x => x.HttpContext!.User).Returns(claimsPrincipal);
            _userManagerMock.Setup(x => x.FindByIdAsync("user-id")).ReturnsAsync((User)null);

            var request = new ChangePasswordRequestDto { OldPassword = "x", NewPassword = "y", ConfirmedPassword = "y" };

            // Act
            var result = await _userService.ChangePasswordAsync(request);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("User not found.");
        }

        [Test]
        public async Task ChangePasswordAsync_ReturnsError_WhenOldPasswordIncorrect()
        {
            var user = new User { Id = Guid.NewGuid() };
            SetupAuthenticatedUser(user.Id.ToString(), user);
            _userManagerMock.Setup(x => x.CheckPasswordAsync(user, "wrong")).ReturnsAsync(false);

            var result = await _userService.ChangePasswordAsync(new ChangePasswordRequestDto
            {
                OldPassword = "wrong",
                NewPassword = "new",
                ConfirmedPassword = "new"
            });

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Current password is incorrect.");
        }

        [Test]
        public async Task ChangePasswordAsync_ReturnsError_WhenConfirmationMismatch()
        {
            var user = new User { Id = Guid.NewGuid() };
            SetupAuthenticatedUser(user.Id.ToString(), user);
            _userManagerMock.Setup(x => x.CheckPasswordAsync(user, "old")).ReturnsAsync(true);

            var result = await _userService.ChangePasswordAsync(new ChangePasswordRequestDto
            {
                OldPassword = "old",
                NewPassword = "newpass",
                ConfirmedPassword = "mismatch"
            });

            result.Success.Should().BeFalse();
            result.Message.Should().Be("New password and confirmation do not match.");
        }

        [Test]
        public async Task ChangePasswordAsync_ReturnsError_WhenChangeFails()
        {
            var user = new User { Id = Guid.NewGuid() };
            SetupAuthenticatedUser(user.Id.ToString(), user);
            _userManagerMock.Setup(x => x.CheckPasswordAsync(user, "old")).ReturnsAsync(true);
            _userManagerMock.Setup(x => x.ChangePasswordAsync(user, "old", "new"))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Some error" }));

            var result = await _userService.ChangePasswordAsync(new ChangePasswordRequestDto
            {
                OldPassword = "old",
                NewPassword = "new",
                ConfirmedPassword = "new"
            });

            result.Success.Should().BeFalse();
            result.Message.Should().Contain("Password change failed");
        }

        [Test]
        public async Task ChangePasswordAsync_ReturnsSuccess_WhenValid()
        {
            var user = new User { Id = Guid.NewGuid() };
            SetupAuthenticatedUser(user.Id.ToString(), user);
            _userManagerMock.Setup(x => x.CheckPasswordAsync(user, "old")).ReturnsAsync(true);
            _userManagerMock.Setup(x => x.ChangePasswordAsync(user, "old", "new"))
                .ReturnsAsync(IdentityResult.Success);

            var result = await _userService.ChangePasswordAsync(new ChangePasswordRequestDto
            {
                OldPassword = "old",
                NewPassword = "new",
                ConfirmedPassword = "new"
            });

            result.Success.Should().BeTrue();
            result.Message.Should().Be("Password changed successfully.");
        }

        private void SetupAuthenticatedUser(string userId, User user)
        {
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim("sub", userId)
            }));

            _httpContextAccessorMock.Setup(x => x.HttpContext!.User).Returns(claimsPrincipal);
            _userManagerMock.Setup(x => x.FindByIdAsync(userId)).ReturnsAsync(user);
        }

        // Acive and inactive user
        [Test]
        public async Task DisableUserAsync_ReturnsFalse_WhenUserNotFound()
        {
            _unitOfWorkMock.Setup(x => x.AdminRepository.GetUserByIdWithRolesAsync(It.IsAny<Guid>())).ReturnsAsync((User)null);

            var result = await _userService.DisableUserAsync(Guid.NewGuid());

            result.Should().BeFalse();
        }

        [Test]
        public async Task DisableUserAsync_ReturnsTrue_WhenAlreadyInactive()
        {
            var user = new User { Id = Guid.NewGuid(), Status = Domain.Enums.EntityStatus.Inactive };
            _unitOfWorkMock.Setup(x => x.AdminRepository.GetUserByIdWithRolesAsync(user.Id)).ReturnsAsync(user);

            var result = await _userService.DisableUserAsync(user.Id);

            result.Should().BeTrue();
        }

        [Test]
        public async Task DisableUserAsync_DisablesUser_WhenActive()
        {
            var user = new User { Id = Guid.NewGuid(), Status = Domain.Enums.EntityStatus.Active };
            _unitOfWorkMock.Setup(x => x.AdminRepository.GetUserByIdWithRolesAsync(user.Id)).ReturnsAsync(user);

            var result = await _userService.DisableUserAsync(user.Id);

            result.Should().BeTrue();
            user.Status.Should().Be(Domain.Enums.EntityStatus.Inactive);
        }

        [Test]
        public async Task ActivateUserAsync_ReturnsFalse_WhenUserNotFound()
        {
            _unitOfWorkMock.Setup(x => x.AdminRepository.GetUserByIdWithRolesAsync(It.IsAny<Guid>())).ReturnsAsync((User)null);

            var result = await _userService.ActivateUserAsync(Guid.NewGuid());

            result.Should().BeFalse();
        }

        [Test]
        public async Task ActivateUserAsync_ReturnsTrue_WhenAlreadyActive()
        {
            var user = new User { Id = Guid.NewGuid(), Status = Domain.Enums.EntityStatus.Active };
            _unitOfWorkMock.Setup(x => x.AdminRepository.GetUserByIdWithRolesAsync(user.Id)).ReturnsAsync(user);

            var result = await _userService.ActivateUserAsync(user.Id);

            result.Should().BeTrue();
        }

        [Test]
        public async Task ActivateUserAsync_ActivatesUser_WhenInactive()
        {
            var user = new User { Id = Guid.NewGuid(), Status = Domain.Enums.EntityStatus.Inactive };
            _unitOfWorkMock.Setup(x => x.AdminRepository.GetUserByIdWithRolesAsync(user.Id)).ReturnsAsync(user);

            var result = await _userService.ActivateUserAsync(user.Id);

            result.Should().BeTrue();
            user.Status.Should().Be(Domain.Enums.EntityStatus.Active);
        }

        // Get user profile
        [Test]
        public async Task GetUserProfileAsync_ThrowsUnauthorizedAccess_WhenUserIsNotAuthenticated()
        {
            // Arrange
            _httpContextAccessorMock.Setup(x => x.HttpContext!.User!.FindFirst("sub"))
                .Returns((Claim)null); // Không có user

            // Act & Assert
            var act = async () => await _userService.GetUserProfileAsync();
            await act.Should().ThrowAsync<UnauthorizedAccessException>()
                .WithMessage("User is not authenticated.");
        }

        [Test]
        public async Task GetUserProfileAsync_ReturnsNull_WhenUserNotFound()
        {
            // Arrange
            var userId = Guid.NewGuid().ToString();
            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
        new Claim("sub", userId)
    }));

            _httpContextAccessorMock.Setup(x => x.HttpContext!.User).Returns(claimsPrincipal);
            _userManagerMock.Setup(x => x.FindByIdAsync(userId)).ReturnsAsync((User)null);

            // Act
            var result = await _userService.GetUserProfileAsync();

            // Assert
            result.Should().BeNull();
        }

        [Test]
        public async Task GetUserProfileAsync_ReturnsUserProfile_WhenUserFound()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User { Id = userId, FullName = "Test User" };
            var userDto = new UserDto { Id = userId, FullName = "Test User" };

            var claimsPrincipal = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
        new Claim("sub", userId.ToString())
        }));

            _httpContextAccessorMock.Setup(x => x.HttpContext!.User).Returns(claimsPrincipal);
            _userManagerMock.Setup(x => x.FindByIdAsync(userId.ToString())).ReturnsAsync(user);
            _userManagerMock.Setup(x => x.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Customer" });
            _mapperMock.Setup(x => x.Map<UserDto>(user)).Returns(userDto);

            // Act
            var result = await _userService.GetUserProfileAsync();

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().Be(userId);
            result.FullName.Should().Be("Test User");
            result.Role.Should().Be("Customer");
        }

        // Update User Profile
        [Test]
        public async Task UpdateUserProfileAsync_ReturnsError_WhenUserNotFound()
        {
            // Arrange
            _unitOfWorkMock.Setup(x => x.AdminRepository.GetUserByIdWithRolesAsync(It.IsAny<Guid>())).ReturnsAsync((User)null);

            var request = new UpdateUserProfileRequestDto
            {
                FullName = "New Name",
                Phone = "123456789"
            };

            // Act
            var result = await _userService.UpdateUserProfileAsync(Guid.NewGuid(), request);

            // Assert
            result.Success.Should().BeFalse();
            result.Message.Should().Be("User not found.");
        }

        [Test]
        public async Task UpdateUserProfileAsync_UpdatesUserSuccessfully()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var user = new User
            {
                Id = userId,
                FullName = "Old Name",
                Phone = "000000000",
                Address = "Old Address",
                Gender = Domain.Enums.Gender.Male,
                Birthday = new DateTime(2000, 1, 1),
                AvatarUrl = "old-avatar.png"
            };

            var request = new UpdateUserProfileRequestDto
            {
                FullName = "New Name",
                Phone = "123456789",
                Address = "New Address",
                Gender = Domain.Enums.Gender.Female,
                Birthday = new DateTime(1999, 12, 31),
                AvatarUrl = "new-avatar.png"
            };

            _unitOfWorkMock.Setup(x => x.AdminRepository.GetUserByIdWithRolesAsync(userId)).ReturnsAsync(user);
            _unitOfWorkMock.Setup(x => x.AdminRepository.UpdateAsync(user)).Returns(Task.CompletedTask);
            _unitOfWorkMock.Setup(x => x.CompleteAsync()).Returns((Task<int>)Task.CompletedTask);

            // Act
            var result = await _userService.UpdateUserProfileAsync(userId, request);

            // Assert
            result.Success.Should().BeTrue();
            result.Message.Should().Be("User profile updated successfully.");

            user.FullName.Should().Be(request.FullName);
            user.Phone.Should().Be(request.Phone);
            user.Address.Should().Be(request.Address);
            user.Gender.Should().Be(request.Gender);
            user.Birthday.Should().Be(request.Birthday);
            user.AvatarUrl.Should().Be(request.AvatarUrl);
        }



    }


}
