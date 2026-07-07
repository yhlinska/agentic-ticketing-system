using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Common;
using TicketingSystem.Application.Dtos;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Services;

public class AuthService(
    IUserRepository userRepository,
    IEmailVerificationTokenRepository tokenRepository,
    IPasswordHasher passwordHasher,
    IEmailSender emailSender,
    ITokenService tokenService,
    IUnitOfWork unitOfWork,
    IOptions<AppOptions> appOptions) : IAuthService
{
    private readonly AppOptions _appOptions = appOptions.Value;

    public async Task SignupAsync(SignupRequest request, CancellationToken ct = default)
    {
        var email = NormalizeEmail(request.Email);

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 8)
            throw new ValidationAppException("Password must contain at least 8 characters.");

        if (await userRepository.EmailExistsAsync(email, ct))
            throw new ConflictAppException("An account with this email address already exists.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Username = request.Username,
            Email = email,
            PasswordHash = passwordHasher.Hash(request.Password),
            EmailVerified = false,
            CreatedAt = DateTime.UtcNow
        };

        userRepository.Add(user);
        await IssueVerificationTokenAsync(user, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = NormalizeEmail(request.Email);
        var user = await userRepository.GetByEmailAsync(email, ct);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAppException("Invalid email or password.");

        if (!user.EmailVerified)
            throw new ForbiddenAppException("Please verify your email address before logging in.");

        var (token, expiresAt) = tokenService.CreateAccessToken(user);
        return new LoginResponse(token, expiresAt, ToDto(user));
    }

    public async Task VerifyEmailAsync(VerifyEmailRequest request, CancellationToken ct = default)
    {
        var hash = HashToken(request.Token);
        var token = await tokenRepository.GetByHashAsync(hash, ct);

        if (token is null || token.ConsumedAt is not null || token.ExpiresAt < DateTime.UtcNow)
            throw new ValidationAppException("This verification link is invalid or has expired.");

        token.ConsumedAt = DateTime.UtcNow;
        token.User.EmailVerified = true;
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task ResendVerificationAsync(ResendVerificationRequest request, CancellationToken ct = default)
    {
        var email = NormalizeEmail(request.Email);
        var user = await userRepository.GetByEmailAsync(email, ct);

        // Do not reveal whether the account exists or is already verified.
        if (user is null || user.EmailVerified)
            return;

        await tokenRepository.InvalidateAllUnusedForUserAsync(user.Id, ct);
        await IssueVerificationTokenAsync(user, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task IssueVerificationTokenAsync(User user, CancellationToken ct)
    {
        var rawToken = GenerateRawToken();
        var entity = new EmailVerificationToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = HashToken(rawToken),
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddHours(_appOptions.EmailVerificationTokenExpiryHours)
        };
        tokenRepository.Add(entity);

        var link = $"{_appOptions.FrontendBaseUrl.TrimEnd('/')}/verify-email?token={Uri.EscapeDataString(rawToken)}";
        var body = $"""
            <p>Welcome to the Ticketing System!</p>
            <p>Please verify your email address by clicking the link below. This link expires in {_appOptions.EmailVerificationTokenExpiryHours} hours.</p>
            <p><a href="{link}">{link}</a></p>
            """;

        await emailSender.SendAsync(user.Email, "Verify your email address", body, ct);
    }

    private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

    private static string GenerateRawToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
        .Replace('+', '-').Replace('/', '_').TrimEnd('=');

    private static string HashToken(string rawToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken)));

    private static UserDto ToDto(User user) => new(user.Id, user.Name, user.Username, user.Email);
}
