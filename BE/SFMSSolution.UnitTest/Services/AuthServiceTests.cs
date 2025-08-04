using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Moq;
using OpenIddict.Abstractions;
using SFMSSolution.Application.DataTransferObjects.Auth.Request;
using SFMSSolution.Application.ExternalService.Email;
using SFMSSolution.Application.ExternalService.OTP;
using SFMSSolution.Application.Services.Auth;
using SFMSSolution.Application.Services.EmailTemplates;
using SFMSSolution.Domain.Entities;
using SFMSSolution.Domain.Enums;
using SFMSSolution.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SFMSSolution.UnitTest.Services
{
    [TestFixture]
    public class AuthServiceTests
    {
        private AuthService _authService;
        private Mock<UserManager<User>> _userManagerMock;
        private Mock<SignInManager<User>> _signInManagerMock;
        private Mock<IEmailService> _emailServiceMock;
        private Mock<IOpenIddictTokenManager> _tokenManagerMock;
        private Mock<IEmailTemplateService> _emailTemplateServiceMock;
        private Mock<IOTPService> _otpServiceMock;

        [SetUp]
        public void SetUp()
        {
            var store = new Mock<IUserStore<User>>();
            _userManagerMock = new Mock<UserManager<User>>(store.Object, null, null, null, null, null, null, null, null);
            _signInManagerMock = new Mock<SignInManager<User>>(_userManagerMock.Object,
                Mock.Of<Microsoft.AspNetCore.Http.IHttpContextAccessor>(),
                Mock.Of<IUserClaimsPrincipalFactory<User>>(),
                null, null, null, null);

            _emailServiceMock = new Mock<IEmailService>();
            _tokenManagerMock = new Mock<IOpenIddictTokenManager>();
            _emailTemplateServiceMock = new Mock<IEmailTemplateService>();
            _otpServiceMock = new Mock<IOTPService>();

            _authService = new AuthService(
                _userManagerMock.Object,
                _signInManagerMock.Object,
                new ConfigurationBuilder().Build(),
                _emailServiceMock.Object,
                _tokenManagerMock.Object,
                _otpServiceMock.Object,
                _emailTemplateServiceMock.Object
            );
        }

        private RegisterRequestDto CreateRequest(
            string email = "user@example.com", string username = "testuser", string phone = "123456789")
        {
            return new RegisterRequestDto
            {
                UserName = username,
                Email = email,
                Phone = phone,
                FullName = "Test User",
                Password = "Password@123",
                ConfirmPassword = "Password@123"
            };
        }

        [Test]
        public async Task RegisterAsync_PasswordMismatch_ReturnsError()
        {
            var request = CreateRequest();
            request.ConfirmPassword = "wrong";

            var result = await _authService.RegisterAsync(request);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Password and Confirm Password do not match.");
        }

        [Test]
        public async Task RegisterAsync_EmailExists_ReturnsError()
        {
            var request = CreateRequest();
            _userManagerMock.Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync(new User());

            var result = await _authService.RegisterAsync(request);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("User with this email already exists.");
        }

        [Test]
        public async Task RegisterAsync_UsernameExists_ReturnsError()
        {
            var request = CreateRequest();
            _userManagerMock.Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((User)null);
            _userManagerMock.Setup(x => x.FindByNameAsync(It.IsAny<string>()))
                .ReturnsAsync(new User());

            var result = await _authService.RegisterAsync(request);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("User with this username already exists.");
        }

        [Test]
        public async Task RegisterAsync_PhoneExists_ReturnsError()
        {
            var request = CreateRequest(phone: "0974209212");
            _userManagerMock.Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((User)null);
            _userManagerMock.Setup(x => x.FindByNameAsync(It.IsAny<string>()))
                .ReturnsAsync((User)null);
            _userManagerMock.Setup(x => x.Users)
                .Returns(new List<User> { new User { Phone = "88888888" } }.AsQueryable());

            var result = await _authService.RegisterAsync(request);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("User with this phone number already exists.");
        }

        [Test]
        public async Task RegisterAsync_CreateUserFails_ReturnsError()
        {
            var request = CreateRequest();
            _userManagerMock.Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync((User)null);
            _userManagerMock.Setup(x => x.FindByNameAsync(It.IsAny<string>()))
                .ReturnsAsync((User)null);
            _userManagerMock.Setup(x => x.Users).Returns(new List<User>().AsQueryable());

            var failedResult = IdentityResult.Failed(new IdentityError { Description = "Create error" });
            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<User>(), It.IsAny<string>()))
                .ReturnsAsync(failedResult);

            var result = await _authService.RegisterAsync(request);

            result.Success.Should().BeFalse();
            result.Message.Should().Contain("Failed to register user");
        }

        [Test]
        public async Task RegisterAsync_AddToRoleFails_ReturnsError()
        {
            var request = CreateRequest();
            _userManagerMock.Setup(x => x.FindByEmailAsync(It.IsAny<string>())).ReturnsAsync((User)null);
            _userManagerMock.Setup(x => x.FindByNameAsync(It.IsAny<string>())).ReturnsAsync((User)null);
            _userManagerMock.Setup(x => x.Users).Returns(new List<User>().AsQueryable());
            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<User>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

            var failedRole = IdentityResult.Failed(new IdentityError { Description = "Role error" });
            _userManagerMock.Setup(x => x.AddToRoleAsync(It.IsAny<User>(), Role.Customer.ToString()))
                .ReturnsAsync(failedRole);

            var result = await _authService.RegisterAsync(request);

            result.Success.Should().BeFalse();
            result.Message.Should().Contain("Failed to assign role");
        }

        [Test]
        public async Task RegisterAsync_EmailSendFails_ReturnsWarning()
        {
            var request = CreateRequest();
            _userManagerMock.Setup(x => x.FindByEmailAsync(It.IsAny<string>())).ReturnsAsync((User)null);
            _userManagerMock.Setup(x => x.FindByNameAsync(It.IsAny<string>())).ReturnsAsync((User)null);
            _userManagerMock.Setup(x => x.Users).Returns(new List<User>().AsQueryable());
            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<User>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(x => x.AddToRoleAsync(It.IsAny<User>(), Role.Customer.ToString())).ReturnsAsync(IdentityResult.Success);

            _emailTemplateServiceMock.Setup(x => x.SendFromTemplateAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>()))
                .ReturnsAsync(new ApiResponse<string>("Failed to send"));

            var result = await _authService.RegisterAsync(request);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("Registration successful, but failed to send confirmation email.");
        }

        [Test]
        public async Task RegisterAsync_ValidRequest_ReturnsSuccess()
        {
            var request = CreateRequest();
            _userManagerMock.Setup(x => x.FindByEmailAsync(It.IsAny<string>())).ReturnsAsync((User)null);
            _userManagerMock.Setup(x => x.FindByNameAsync(It.IsAny<string>())).ReturnsAsync((User)null);
            _userManagerMock.Setup(x => x.Users).Returns(new List<User>().AsQueryable());
            _userManagerMock.Setup(x => x.CreateAsync(It.IsAny<User>(), It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(x => x.AddToRoleAsync(It.IsAny<User>(), Role.Customer.ToString())).ReturnsAsync(IdentityResult.Success);
            _emailTemplateServiceMock.Setup(x => x.SendFromTemplateAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>()))
                .ReturnsAsync(new ApiResponse<string>(string.Empty, "Sent"));

            var result = await _authService.RegisterAsync(request);

            result.Success.Should().BeTrue();
            result.Message.Should().Be("Registration successful. A confirmation email has been sent.");
        }

        // Send OTP
        #region SendOtpAsync

        [Test]
        public async Task SendOtpAsync_ShouldSendOtp_WhenEmailExists()
        {
            var user = new User { Email = "test@example.com", Status = EntityStatus.Active, FullName = "Test" };
            _userManagerMock.Setup(x => x.Users)
                .Returns(new List<User> { user }.AsQueryable());
            _otpServiceMock.Setup(x => x.GenerateOTP()).Returns("123456");
            _emailTemplateServiceMock.Setup(x => x.SendFromTemplateAsync(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<Dictionary<string, string>>()))
                .ReturnsAsync(new ApiResponse<string>(string.Empty, "Sent"));

            var result = await _authService.SendOtpAsync(user.Email);

            result.Success.Should().BeTrue();
        }

        [Test]
        public async Task SendOtpAsync_ShouldReturnSuccess_WhenEmailNotFound()
        {
            _userManagerMock.Setup(x => x.Users).Returns(new List<User>().AsQueryable());

            var result = await _authService.SendOtpAsync("notfound@example.com");

            result.Success.Should().BeTrue();
        }

        [Test]
        public async Task SendOtpAsync_ShouldReturnError_WhenAccountInactive()
        {
            var user = new User { Email = "test@example.com", Status = EntityStatus.Inactive };
            _userManagerMock.Setup(x => x.Users)
                .Returns(new List<User> { user }.AsQueryable());

            var result = await _authService.SendOtpAsync(user.Email);

            result.Success.Should().BeFalse();
            result.Message.Should().Be("This account has been deactivated.");
        }

        #endregion


        // ResetPassword
        #region ResetPasswordAsync

        [Test]
        public async Task ResetPasswordAsync_ShouldReset_WhenValid()
        {
            var user = new User { Email = "test@example.com" };
            _userManagerMock.Setup(x => x.Users).Returns(new List<User> { user }.AsQueryable());
            _userManagerMock.Setup(x => x.HasPasswordAsync(user)).ReturnsAsync(true);
            _userManagerMock.Setup(x => x.RemovePasswordAsync(user)).ReturnsAsync(IdentityResult.Success);
            _userManagerMock.Setup(x => x.AddPasswordAsync(user, It.IsAny<string>())).ReturnsAsync(IdentityResult.Success);

            var result = await _authService.ResetPasswordAsync(user.Email, "NewPass123", "NewPass123");

            result.Success.Should().BeTrue();
        }

        [Test]
        public async Task ResetPasswordAsync_ShouldReturnError_WhenPasswordMismatch()
        {
            var result = await _authService.ResetPasswordAsync("test@example.com", "1234", "5678");

            result.Success.Should().BeFalse();
        }

        [Test]
        public async Task ResetPasswordAsync_ShouldReturnError_WhenRemovePasswordFails()
        {
            var user = new User { Email = "test@example.com" };
            _userManagerMock.Setup(x => x.Users).Returns(new List<User> { user }.AsQueryable());
            _userManagerMock.Setup(x => x.HasPasswordAsync(user)).ReturnsAsync(true);
            _userManagerMock.Setup(x => x.RemovePasswordAsync(user)).ReturnsAsync(IdentityResult.Failed());

            var result = await _authService.ResetPasswordAsync(user.Email, "NewPass123", "NewPass123");

            result.Success.Should().BeFalse();
        }

        [Test]
        public async Task ResetPasswordAsync_ShouldReturnError_WhenAddPasswordFails()
        {
            var user = new User { Email = "test@example.com" };
            _userManagerMock.Setup(x => x.Users).Returns(new List<User> { user }.AsQueryable());
            _userManagerMock.Setup(x => x.HasPasswordAsync(user)).ReturnsAsync(false);
            _userManagerMock.Setup(x => x.AddPasswordAsync(user, It.IsAny<string>())).ReturnsAsync(IdentityResult.Failed());

            var result = await _authService.ResetPasswordAsync(user.Email, "NewPass123", "NewPass123");

            result.Success.Should().BeFalse();
        }

        #endregion

    }
}
