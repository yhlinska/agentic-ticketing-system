using TicketingSystem.Application.Dtos;

namespace TicketingSystem.Application.Abstractions;

public interface IAuthService
{
    Task SignupAsync(SignupRequest request, CancellationToken ct = default);
    Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task VerifyEmailAsync(VerifyEmailRequest request, CancellationToken ct = default);
    Task ResendVerificationAsync(ResendVerificationRequest request, CancellationToken ct = default);
}
