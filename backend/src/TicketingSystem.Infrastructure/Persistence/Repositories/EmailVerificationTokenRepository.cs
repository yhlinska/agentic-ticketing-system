using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Infrastructure.Persistence.Repositories;

public class EmailVerificationTokenRepository(AppDbContext context) : IEmailVerificationTokenRepository
{
    public void Add(EmailVerificationToken token) => context.EmailVerificationTokens.Add(token);

    public Task<EmailVerificationToken?> GetByHashAsync(string tokenHash, CancellationToken ct = default) =>
        context.EmailVerificationTokens.Include(t => t.User).FirstOrDefaultAsync(t => t.TokenHash == tokenHash, ct);

    public async Task InvalidateAllUnusedForUserAsync(Guid userId, CancellationToken ct = default)
    {
        var unused = await context.EmailVerificationTokens
            .Where(t => t.UserId == userId && t.ConsumedAt == null)
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        foreach (var token in unused)
            token.ConsumedAt = now;
    }
}
