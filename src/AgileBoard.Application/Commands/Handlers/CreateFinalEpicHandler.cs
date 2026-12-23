using AgileBoard.Application.Abstractions;
using AgileBoard.Core.DomainServices.Creation;
using AgileBoard.Core.Entities;
using AgileBoard.Core.Repositories;
using AgileBoard.Core.ValueObjects;

namespace AgileBoard.Application.Commands.Handlers;

public sealed class CreateFinalEpicHandler : ICommandHandler<CreateFinalEpic>
{
    private readonly IEpicRepository _epicRepository;
    private readonly IEpicCreationService _epicCreationService;

    public CreateFinalEpicHandler(IEpicRepository epicRepository, IEpicCreationService epicCreationService)
    {
        _epicRepository = epicRepository;
        _epicCreationService = epicCreationService;
    }

    public async Task HandleAsync(CreateFinalEpic command)
    {
        var epic = new FinalEpic(command.Id, command.Name, command.Status, command.Description, command.AcceptanceCriteria, command.CreatedDate);

        await _epicCreationService.CreateFinalEpicForRestrictedJobTitles(_epicRepository, epic, JobTitle.BusinessAnalyst);
    }
}
