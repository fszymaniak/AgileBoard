using AgileBoard.Application.Queries;
using AgileBoard.Core.Entities;
using AgileBoard.Core.Exceptions;
using AgileBoard.Infrastructure.DAL;
using AgileBoard.Infrastructure.DAL.Handlers;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Xunit;

namespace AgileBoard.Unit.Tests.Queries;

public class EpicQueryHandlersTests : IDisposable
{
    [Fact]
    public async Task given_final_epic_get_epic_should_return_all_fields()
    {
        var dto = await new GetEpicHandler(_dbContext).HandleAsync(new GetEpic(_finalEpic.Id));

        dto.Id.ShouldBe(_finalEpic.Id.Value);
        dto.Name.ShouldBe("Final");
        dto.Status.ShouldBe("New");
        dto.Description.ShouldBe("Description");
        dto.AcceptanceCriteria.ShouldBe("AcceptanceCriteria");
        dto.CreatedDate.ShouldBe(_finalEpic.CreatedDate.Value);
    }

    [Fact]
    public async Task given_draft_epic_get_epic_should_leave_final_only_fields_empty()
    {
        var dto = await new GetEpicHandler(_dbContext).HandleAsync(new GetEpic(_draftEpic.Id));

        dto.Name.ShouldBe("Draft");
        dto.Status.ShouldBeNull();
        dto.Description.ShouldBeNull();
        dto.AcceptanceCriteria.ShouldBeNull();
    }

    [Fact]
    public async Task given_not_existing_epic_get_epic_should_throw_exception()
    {
        var handler = new GetEpicHandler(_dbContext);

        await Should.ThrowAsync<EpicDoesNotExistException>(() => handler.HandleAsync(new GetEpic(Guid.NewGuid())));
    }

    [Fact]
    public async Task get_epics_should_return_draft_and_final_epics_without_tracking_them()
    {
        var dtos = await new GetEpicsHandler(_dbContext).HandleAsync(new GetEpics());

        dtos.Select(x => x.Id).ShouldBe(new[] { _draftEpic.Id.Value, _finalEpic.Id.Value }, ignoreOrder: true);
        _dbContext.ChangeTracker.Entries().ShouldBeEmpty();
    }

    #region Arrange

    private readonly AgileBoardDbContext _dbContext;
    private readonly DraftEpic _draftEpic = new(Guid.NewGuid(), "Draft", DateTimeOffset.UtcNow);
    private readonly FinalEpic _finalEpic = new(Guid.NewGuid(), "Final", "New", "Description", "AcceptanceCriteria", DateTimeOffset.UtcNow);

    public EpicQueryHandlersTests()
    {
        var options = new DbContextOptionsBuilder<AgileBoardDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _dbContext = new AgileBoardDbContext(options);
        _dbContext.Epics.AddRange(_draftEpic, _finalEpic);
        _dbContext.SaveChanges();
        _dbContext.ChangeTracker.Clear();
    }

    public void Dispose() => _dbContext.Dispose();

    #endregion
}
