using Microsoft.Extensions.Options;
using Moq;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Common;
using TicketingSystem.Application.Dtos;
using TicketingSystem.Application.Services;
using TicketingSystem.Domain.Entities;
using Xunit;

namespace TicketingSystem.UnitTests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IEmailVerificationTokenRepository> _tokenRepository = new();
    private readonly Mock<IPasswordHasher> _passwordHasher = new();
    private readonly Mock<IEmailSender> _emailSender = new();
    private readonly Mock<ITokenService> _tokenService = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        var options = Options.Create(new AppOptions { FrontendBaseUrl = "http://localhost", EmailVerificationTokenExpiryHours = 24 });
        _sut = new AuthService(
            _userRepository.Object,
            _tokenRepository.Object,
            _passwordHasher.Object,
            _emailSender.Object,
            _tokenService.Object,
            _unitOfWork.Object,
            options);
    }

    [Fact]
    public async Task SignupAsync_WithShortPassword_ThrowsValidationException()
    {
        var request = new SignupRequest("Jane Doe", "jane", "jane@example.com", "short");

        await Assert.ThrowsAsync<ValidationAppException>(() => _sut.SignupAsync(request));
    }

    [Fact]
    public async Task SignupAsync_WithExistingEmail_ThrowsConflictException_CaseInsensitively()
    {
        _userRepository.Setup(r => r.EmailExistsAsync("jane@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var request = new SignupRequest("Jane Doe", "jane", "  Jane@Example.com  ", "longenoughpassword");

        await Assert.ThrowsAsync<ConflictAppException>(() => _sut.SignupAsync(request));
    }

    [Fact]
    public async Task SignupAsync_WithNewEmail_IssuesVerificationEmail()
    {
        _userRepository.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _passwordHasher.Setup(h => h.Hash(It.IsAny<string>())).Returns("hashed");
        var request = new SignupRequest("Jane Doe", "jane", "jane@example.com", "longenoughpassword");

        await _sut.SignupAsync(request);

        _userRepository.Verify(r => r.Add(It.Is<User>(u => u.Email == "jane@example.com" && !u.EmailVerified)), Times.Once);
        _tokenRepository.Verify(r => r.Add(It.IsAny<EmailVerificationToken>()), Times.Once);
        _emailSender.Verify(e => e.SendAsync("jane@example.com", It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WithUnverifiedEmail_ThrowsForbiddenException()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "jane@example.com", PasswordHash = "hashed", EmailVerified = false };
        _userRepository.Setup(r => r.GetByEmailAsync("jane@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

        await Assert.ThrowsAsync<ForbiddenAppException>(() => _sut.LoginAsync(new LoginRequest("jane@example.com", "password")));
    }

    [Fact]
    public async Task LoginAsync_WithWrongPassword_ThrowsUnauthorizedException()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "jane@example.com", PasswordHash = "hashed", EmailVerified = true };
        _userRepository.Setup(r => r.GetByEmailAsync("jane@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _passwordHasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

        await Assert.ThrowsAsync<UnauthorizedAppException>(() => _sut.LoginAsync(new LoginRequest("jane@example.com", "wrong")));
    }

    [Fact]
    public async Task VerifyEmailAsync_WithExpiredToken_ThrowsValidationException()
    {
        var user = new User { Id = Guid.NewGuid(), EmailVerified = false };
        var token = new EmailVerificationToken
        {
            Id = Guid.NewGuid(),
            User = user,
            ExpiresAt = DateTime.UtcNow.AddHours(-1),
            ConsumedAt = null
        };
        _tokenRepository.Setup(r => r.GetByHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(token);

        await Assert.ThrowsAsync<ValidationAppException>(() => _sut.VerifyEmailAsync(new VerifyEmailRequest("raw-token")));
        Assert.False(user.EmailVerified);
    }

    [Fact]
    public async Task VerifyEmailAsync_WithAlreadyConsumedToken_ThrowsValidationException_EnforcingSingleUse()
    {
        var user = new User { Id = Guid.NewGuid(), EmailVerified = false };
        var token = new EmailVerificationToken
        {
            Id = Guid.NewGuid(),
            User = user,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            ConsumedAt = DateTime.UtcNow.AddMinutes(-5)
        };
        _tokenRepository.Setup(r => r.GetByHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(token);

        await Assert.ThrowsAsync<ValidationAppException>(() => _sut.VerifyEmailAsync(new VerifyEmailRequest("raw-token")));
    }

    [Fact]
    public async Task VerifyEmailAsync_WithValidUnusedToken_MarksUserVerifiedAndConsumesToken()
    {
        var user = new User { Id = Guid.NewGuid(), EmailVerified = false };
        var token = new EmailVerificationToken
        {
            Id = Guid.NewGuid(),
            User = user,
            ExpiresAt = DateTime.UtcNow.AddHours(1),
            ConsumedAt = null
        };
        _tokenRepository.Setup(r => r.GetByHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(token);

        await _sut.VerifyEmailAsync(new VerifyEmailRequest("raw-token"));

        Assert.True(user.EmailVerified);
        Assert.NotNull(token.ConsumedAt);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResendVerificationAsync_InvalidatesPriorTokensBeforeIssuingNewOne()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "jane@example.com", EmailVerified = false };
        _userRepository.Setup(r => r.GetByEmailAsync("jane@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var callOrder = new List<string>();
        _tokenRepository.Setup(r => r.InvalidateAllUnusedForUserAsync(user.Id, It.IsAny<CancellationToken>()))
            .Callback(() => callOrder.Add("invalidate"))
            .Returns(Task.CompletedTask);
        _tokenRepository.Setup(r => r.Add(It.IsAny<EmailVerificationToken>()))
            .Callback(() => callOrder.Add("add"));

        await _sut.ResendVerificationAsync(new ResendVerificationRequest("jane@example.com"));

        Assert.Equal(["invalidate", "add"], callOrder);
    }

    [Fact]
    public async Task ResendVerificationAsync_ForAlreadyVerifiedUser_DoesNothing()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "jane@example.com", EmailVerified = true };
        _userRepository.Setup(r => r.GetByEmailAsync("jane@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);

        await _sut.ResendVerificationAsync(new ResendVerificationRequest("jane@example.com"));

        _tokenRepository.Verify(r => r.Add(It.IsAny<EmailVerificationToken>()), Times.Never);
    }
}
