using AgileBoard.Application.Abstractions;
using AgileBoard.Core.DomainServices.Update;
using AgileBoard.Core.Entities;
using AgileBoard.Core.Exceptions;
using AgileBoard.Core.Repositories;
using AgileBoard.Core.ValueObjects;

namespace AgileBoard.Application.Commands.Handlers;

public sealed class UpdateDraftEpicHandler : ICommandHandler<UpdateDraftEpic>
{
    private readonly IEpicRepository _epicRepository;
    private readonly IEpicUpdateService _epicUpdateService;

    public UpdateDraftEpicHandler(IEpicRepository epicRepository, IEpicUpdateService epicUpdateService)
    {
        _epicRepository = epicRepository;
        _epicUpdateService = epicUpdateService;
    }

    public async Task HandleAsync(UpdateDraftEpic command)
    {
        var epic = await _epicRepository.GetEpicAsync<DraftEpic>(command.Id) ?? throw new EpicDoesNotExistException();

        await _epicUpdateService.UpdateDraftEpicForRestrictedJobTitles(_epicRepository, epic, command.Name, JobTitle.BusinessAnalyst);
    }
}
