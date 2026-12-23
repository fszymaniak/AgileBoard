using AgileBoard.Application.Commands;
using AgileBoard.Application.Commands.Handlers;
using AgileBoard.Core.DomainServices.Creation;
using AgileBoard.Core.DomainServices.Update;
using AgileBoard.Core.Entities;
using AgileBoard.Core.Exceptions;
using AgileBoard.Core.Policies;
using AgileBoard.Core.Repositories;
using AgileBoard.Core.ValueObjects;
using AgileBoard.Infrastructure.DAL.Repositories;
using Shouldly;
using Xunit;

namespace AgileBoard.Unit.Tests.Commands;

public class EpicCommandHandlersTests
{
    [Fact]
    public async Task given_valid_command_create_final_epic_should_add_epic()
    {
        await CreateFinalEpicAsync();

        var epic = await _epicRepository.GetEpicAsync<FinalEpic>(_epicId);

        epic.ShouldNotBeNull();
        epic.Name.ShouldBe<Name>("Name");
        epic.Status.ShouldBe<Status>("New");
        epic.Description.ShouldBe<Description>("Description");
        epic.AcceptanceCriteria.ShouldBe<AcceptanceCriteria>("AcceptanceCriteria");
        epic.CreatedDate.ShouldBe<Date>(_createdDate);
    }

    [Fact]
    public async Task given_valid_command_create_draft_epic_should_add_epic()
    {
        await CreateDraftEpicAsync();

        var epic = await _epicRepository.GetEpicAsync<DraftEpic>(_epicId);

        epic.ShouldNotBeNull();
        epic.Name.ShouldBe<Name>("Name");
        epic.CreatedDate.ShouldBe<Date>(_createdDate);
    }

    [Fact]
    public async Task given_existing_epic_update_final_epic_should_change_all_fields()
    {
        await CreateFinalEpicAsync();

        await new UpdateFinalEpicHandler(_epicRepository, _epicUpdateService).HandleAsync(
            new UpdateFinalEpic(_epicId, "NameUpdated", "StatusUpdated", "DescriptionUpdated", "AcceptanceCriteriaUpdated"));

        var epic = await _epicRepository.GetEpicAsync<FinalEpic>(_epicId);
        epic!.Name.ShouldBe<Name>("NameUpdated");
        epic.Status.ShouldBe<Status>("StatusUpdated");
        epic.Description.ShouldBe<Description>("DescriptionUpdated");
        epic.AcceptanceCriteria.ShouldBe<AcceptanceCriteria>("AcceptanceCriteriaUpdated");
    }

    [Fact]
    public async Task given_existing_epic_update_draft_epic_should_change_name()
    {
        await CreateDraftEpicAsync();

        await new UpdateDraftEpicHandler(_epicRepository, _epicUpdateService).HandleAsync(new UpdateDraftEpic(_epicId, "NameUpdated"));

        var epic = await _epicRepository.GetEpicAsync<DraftEpic>(_epicId);
        epic!.Name.ShouldBe<Name>("NameUpdated");
    }

    [Fact]
    public async Task given_not_existing_epic_update_final_epic_should_throw_exception()
    {
        var handler = new UpdateFinalEpicHandler(_epicRepository, _epicUpdateService);

        await Should.ThrowAsync<EpicDoesNotExistException>(() => handler.HandleAsync(
            new UpdateFinalEpic(_epicId, "Name", "Status", "Description", "AcceptanceCriteria")));
    }

    [Fact]
    public async Task given_final_epic_update_draft_epic_should_throw_exception()
    {
        await CreateFinalEpicAsync();
        var handler = new UpdateDraftEpicHandler(_epicRepository, _epicUpdateService);

        await Should.ThrowAsync<EpicDoesNotExistException>(() => handler.HandleAsync(new UpdateDraftEpic(_epicId, "Name")));
    }

    [Fact]
    public async Task given_existing_epic_delete_epic_should_remove_epic()
    {
        await CreateFinalEpicAsync();

        await new DeleteEpicHandler(_epicRepository).HandleAsync(new DeleteEpic(_epicId));

        await Should.ThrowAsync<EpicDoesNotExistException>(() => _epicRepository.GetEpicAsync<Epic>(_epicId));
    }

    [Fact]
    public async Task given_not_existing_epic_delete_epic_should_throw_exception()
    {
        var handler = new DeleteEpicHandler(_epicRepository);

        await Should.ThrowAsync<EpicDoesNotExistException>(() => handler.HandleAsync(new DeleteEpic(_epicId)));
    }

    #region Arrange

    // InMemoryEpicRepository keeps epics in a static list, so every test uses its own id.
    private readonly Guid _epicId = Guid.NewGuid();
    private readonly DateTimeOffset _createdDate = DateTimeOffset.UtcNow;
    private readonly IEpicRepository _epicRepository = new InMemoryEpicRepository();
    private readonly IEpicCreationService _epicCreationService;
    private readonly IEpicUpdateService _epicUpdateService;

    public EpicCommandHandlersTests()
    {
        var policies = new List<IEpicPolicy> { new BusinessAnalystEpicCreationPolicy() };
        _epicCreationService = new EpicCreationService(policies);
        _epicUpdateService = new EpicUpdateService(policies);
    }

    private Task CreateFinalEpicAsync() => new CreateFinalEpicHandler(_epicRepository, _epicCreationService)
        .HandleAsync(new CreateFinalEpic(_epicId, "Name", "New", "Description", "AcceptanceCriteria", _createdDate));

    private Task CreateDraftEpicAsync() => new CreateDraftEpicHandler(_epicRepository, _epicCreationService)
        .HandleAsync(new CreateDraftEpic(_epicId, "Name", _createdDate));

    #endregion
}
