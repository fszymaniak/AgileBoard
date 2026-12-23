using AgileBoard.Application.Abstractions;
using AgileBoard.Core.DomainServices.Creation;
using AgileBoard.Core.Entities;
using AgileBoard.Core.Repositories;
using AgileBoard.Core.ValueObjects;

namespace AgileBoard.Application.Commands.Handlers;

public sealed class CreateDraftEpicHandler : ICommandHandler<CreateDraftEpic>
{
    private readonly IEpicRepository _epicRepository;
    private readonly IEpicCreationService _epicCreationService;

    public CreateDraftEpicHandler(IEpicRepository epicRepository, IEpicCreationService epicCreationService)
    {
        _epicRepository = epicRepository;
        _epicCreationService = epicCreationService;
    }

    public async Task HandleAsync(CreateDraftEpic command)
    {
        var epic = new DraftEpic(command.Id, command.Name, command.CreatedDate);

        await _epicCreationService.CreateDraftEpicForRestrictedJobTitles(_epicRepository, epic, JobTitle.BusinessAnalyst);
    }
}
