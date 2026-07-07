using Moq;
using TicketingSystem.Application.Abstractions;
using TicketingSystem.Application.Common;
using TicketingSystem.Application.Dtos;
using TicketingSystem.Application.Services;
using TicketingSystem.Domain.Entities;
using TicketingSystem.Domain.Enums;
using Xunit;

namespace TicketingSystem.UnitTests.Services;

public class TicketServiceTests
{
    private readonly Mock<ITicketRepository> _ticketRepository = new();
    private readonly Mock<IEpicRepository> _epicRepository = new();
    private readonly Mock<ITeamRepository> _teamRepository = new();
    private readonly Mock<IUserRepository> _userRepository = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly TicketService _sut;

    public TicketServiceTests()
    {
        _sut = new TicketService(_ticketRepository.Object, _epicRepository.Object, _teamRepository.Object, _userRepository.Object, _unitOfWork.Object);
    }

    [Theory]
    [InlineData(TicketState.New, TicketState.Done)]
    [InlineData(TicketState.Done, TicketState.New)]
    [InlineData(TicketState.InProgress, TicketState.ReadyForAcceptance)]
    public async Task UpdateStateAsync_AllowsAnyToAnyTransition(TicketState from, TicketState to)
    {
        var ticket = new Ticket { Id = Guid.NewGuid(), State = from, ModifiedAt = DateTime.UtcNow.AddDays(-1) };
        _ticketRepository.Setup(r => r.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ticket);

        var result = await _sut.UpdateStateAsync(ticket.Id, new UpdateTicketStateRequest(to));

        Assert.Equal(to, result.State);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStateAsync_UpdatesModifiedAt()
    {
        var originalModifiedAt = DateTime.UtcNow.AddDays(-1);
        var ticket = new Ticket { Id = Guid.NewGuid(), State = TicketState.New, ModifiedAt = originalModifiedAt };
        _ticketRepository.Setup(r => r.GetByIdAsync(ticket.Id, It.IsAny<CancellationToken>())).ReturnsAsync(ticket);

        var result = await _sut.UpdateStateAsync(ticket.Id, new UpdateTicketStateRequest(TicketState.InProgress));

        Assert.True(result.ModifiedAt > originalModifiedAt);
    }

    [Fact]
    public async Task UpdateStateAsync_ForUnknownTicket_ThrowsNotFoundException()
    {
        _ticketRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Ticket?)null);

        await Assert.ThrowsAsync<NotFoundAppException>(() =>
            _sut.UpdateStateAsync(Guid.NewGuid(), new UpdateTicketStateRequest(TicketState.Done)));
    }

    [Fact]
    public async Task GetByTeamAsync_PassesFilterThroughToRepository_ForAndCombination()
    {
        var teamId = Guid.NewGuid();
        var epicId = Guid.NewGuid();
        var filter = new TicketFilter { Type = TicketType.Bug, EpicId = epicId, Search = "login" };
        _ticketRepository.Setup(r => r.GetByTeamAsync(teamId, filter, It.IsAny<CancellationToken>())).ReturnsAsync([]);

        await _sut.GetByTeamAsync(teamId, filter);

        _ticketRepository.Verify(r => r.GetByTeamAsync(teamId, filter, It.IsAny<CancellationToken>()), Times.Once);
    }
}
