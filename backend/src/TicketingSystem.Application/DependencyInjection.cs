using Microsoft.Extensions.DependencyInjection;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Services;

namespace TicketingSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITicketService, TicketService>();
        services.AddScoped<ITeamService, TeamService>();
        services.AddScoped<IEpicService, EpicService>();
        services.AddScoped<ICommentService, CommentService>();

        return services;
    }
}
