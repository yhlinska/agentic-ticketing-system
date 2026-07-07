using Microsoft.EntityFrameworkCore;
using TicketingSystem.Application.Dtos;
using TicketingSystem.Domain.Entities;
using TicketingSystem.Domain.Enums;
using TicketingSystem.Infrastructure.Persistence;
using TicketingSystem.Infrastructure.Persistence.Repositories;
using Xunit;

namespace TicketingSystem.UnitTests.Persistence;

public class TicketRepositoryTests
{
    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static (Team team, Epic epicA, Epic epicB, User user) SeedBase(AppDbContext context)
    {
        var team = new Team { Id = Guid.NewGuid(), Name = "Team A", CreatedAt = DateTime.UtcNow, ModifiedAt = DateTime.UtcNow };
        var epicA = new Epic { Id = Guid.NewGuid(), Title = "Epic A", TeamId = team.Id, CreatedAt = DateTime.UtcNow, ModifiedAt = DateTime.UtcNow };
        var epicB = new Epic { Id = Guid.NewGuid(), Title = "Epic B", TeamId = team.Id, CreatedAt = DateTime.UtcNow, ModifiedAt = DateTime.UtcNow };
        var user = new User { Id = Guid.NewGuid(), Name = "Jane", Username = "jane", Email = "jane@example.com", PasswordHash = "x" };
        context.Teams.Add(team);
        context.Epics.AddRange(epicA, epicB);
        context.Users.Add(user);
        return (team, epicA, epicB, user);
    }

    [Fact]
    public async Task GetByTeamAsync_CombinesTypeEpicAndSearchFilters_WithAndLogic()
    {
        await using var context = CreateContext();
        var (team, epicA, epicB, user) = SeedBase(context);

        var matching = NewTicket(team.Id, epicA.Id, user.Id, TicketType.Bug, "Fix Login Button");
        var wrongType = NewTicket(team.Id, epicA.Id, user.Id, TicketType.Feature, "Fix Login Button");
        var wrongEpic = NewTicket(team.Id, epicB.Id, user.Id, TicketType.Bug, "Fix Login Button");
        var wrongSearch = NewTicket(team.Id, epicA.Id, user.Id, TicketType.Bug, "Something else entirely");

        context.Tickets.AddRange(matching, wrongType, wrongEpic, wrongSearch);
        await context.SaveChangesAsync();

        var repository = new TicketRepository(context);
        var filter = new TicketFilter { Type = TicketType.Bug, EpicId = epicA.Id, Search = "login" };

        var result = await repository.GetByTeamAsync(team.Id, filter);

        Assert.Single(result);
        Assert.Equal(matching.Id, result[0].Id);
    }

    [Fact]
    public async Task GetByTeamAsync_SearchIsCaseInsensitiveSubstringMatch()
    {
        await using var context = CreateContext();
        var (team, epicA, _, user) = SeedBase(context);

        var ticket = NewTicket(team.Id, epicA.Id, user.Id, TicketType.Bug, "Fix LOGIN Button");
        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        var repository = new TicketRepository(context);
        var result = await repository.GetByTeamAsync(team.Id, new TicketFilter { Search = "login" });

        Assert.Single(result);
    }

    [Fact]
    public async Task GetByTeamAsync_OrdersByModifiedAtDescending()
    {
        await using var context = CreateContext();
        var (team, epicA, _, user) = SeedBase(context);

        var older = NewTicket(team.Id, epicA.Id, user.Id, TicketType.Bug, "Older");
        older.ModifiedAt = DateTime.UtcNow.AddHours(-2);
        var newer = NewTicket(team.Id, epicA.Id, user.Id, TicketType.Bug, "Newer");
        newer.ModifiedAt = DateTime.UtcNow;

        context.Tickets.AddRange(older, newer);
        await context.SaveChangesAsync();

        var repository = new TicketRepository(context);
        var result = await repository.GetByTeamAsync(team.Id, new TicketFilter());

        Assert.Equal(newer.Id, result[0].Id);
        Assert.Equal(older.Id, result[1].Id);
    }

    private static Ticket NewTicket(Guid teamId, Guid epicId, Guid userId, TicketType type, string title) => new()
    {
        Id = Guid.NewGuid(),
        Type = type,
        State = TicketState.New,
        Title = title,
        Body = "body",
        CreatedAt = DateTime.UtcNow,
        ModifiedAt = DateTime.UtcNow,
        TeamId = teamId,
        EpicId = epicId,
        CreatedByUserId = userId
    };
}
