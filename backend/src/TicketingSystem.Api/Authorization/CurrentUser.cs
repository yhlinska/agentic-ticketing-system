using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace TicketingSystem.Api.Authorization;

public class CurrentUser(IHttpContextAccessor httpContextAccessor)
{
    public Guid UserId
    {
        get
        {
            var sub = httpContextAccessor.HttpContext?.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                ?? httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            return sub is not null && Guid.TryParse(sub, out var id) ? id : throw new InvalidOperationException("No authenticated user.");
        }
    }
}
