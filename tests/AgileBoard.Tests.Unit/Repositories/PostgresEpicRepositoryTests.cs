using AgileBoard.Core.Entities;
using AgileBoard.Core.ValueObjects;
using AgileBoard.Infrastructure.DAL;
using AgileBoard.Infrastructure.DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Xunit;

namespace AgileBoard.Unit.Tests.Repositories;

public class PostgresEpicRepositoryTests
{
    [Fact]
    public async Task given_changed_final_epic_update_should_persist_all_fields()
    {
        var id = Guid.NewGuid();
        await AddAsync(new FinalEpic(id, "Name", "New", "Description", "AcceptanceCriteria", DateTimeOffset.UtcNow));

        await using (var dbContext = CreateDbContext())
        {
            var repository = new PostgresEpicRepository(dbContext);
            var epic = await repository.GetEpicAsync<FinalEpic>(id);
            epic!.ChangeName("NameUpdated");
            epic.ChangeStatus("StatusUpdated");
            epic.ChangeDescription("DescriptionUpdated");
            epic.ChangeAcceptanceCriteria("AcceptanceCriteriaUpdated");
            await repository.UpdateEpicAsync(epic);
        }

        // A separate context, so the values come from the store and not from the change tracker.
        await using var readContext = CreateDbContext();
        var saved = await readContext.Epics.OfType<FinalEpic>().SingleAsync();
        saved.Name.ShouldBe<Name>("NameUpdated");
        saved.Status.ShouldBe<Status>("StatusUpdated");
        saved.Description.ShouldBe<Description>("DescriptionUpdated");
        saved.AcceptanceCriteria.ShouldBe<AcceptanceCriteria>("AcceptanceCriteriaUpdated");
    }

    [Fact]
    public async Task given_changed_draft_epic_update_should_persist_name()
    {
        var id = Guid.NewGuid();
        await AddAsync(new DraftEpic(id, "Name", DateTimeOffset.UtcNow));

        await using (var dbContext = CreateDbContext())
        {
            var repository = new PostgresEpicRepository(dbContext);
            var epic = await repository.GetEpicAsync<DraftEpic>(id);
            epic!.ChangeName("NameUpdated");
            await repository.UpdateEpicAsync(epic);
        }

        await using var readContext = CreateDbContext();
        var saved = await readContext.Epics.SingleAsync();
        saved.Name.ShouldBe<Name>("NameUpdated");
    }

    #region Arrange

    private readonly string _databaseName = Guid.NewGuid().ToString();

    private AgileBoardDbContext CreateDbContext() => new(new DbContextOptionsBuilder<AgileBoardDbContext>()
        .UseInMemoryDatabase(_databaseName)
        .Options);

    private async Task AddAsync(Epic epic)
    {
        await using var dbContext = CreateDbContext();
        await new PostgresEpicRepository(dbContext).AddEpicAsync(epic);
    }

    #endregion
}
