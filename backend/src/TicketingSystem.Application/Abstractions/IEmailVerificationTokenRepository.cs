using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Abstractions;

public interface IEmailVerificationTokenRepository
{
    void Add(EmailVerificationToken token);
    Task<EmailVerificationToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default);
    Task InvalidateAllUnusedForUserAsync(Guid userId, CancellationToken ct = default);
}
