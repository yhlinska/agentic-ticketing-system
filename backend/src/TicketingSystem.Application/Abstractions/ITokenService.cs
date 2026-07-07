using TicketingSystem.Domain.Entities;

namespace TicketingSystem.Application.Abstractions;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) CreateAccessToken(User user);
}
