using AgileBoard.Application.Abstractions;
using AgileBoard.Core.DomainServices.Update;
using AgileBoard.Core.Entities;
using AgileBoard.Core.Exceptions;
using AgileBoard.Core.Repositories;
using AgileBoard.Core.ValueObjects;

namespace AgileBoard.Application.Commands.Handlers;

public sealed class UpdateFinalEpicHandler : ICommandHandler<UpdateFinalEpic>
{
    private readonly IEpicRepository _epicRepository;
    private readonly IEpicUpdateService _epicUpdateService;

    public UpdateFinalEpicHandler(IEpicRepository epicRepository, IEpicUpdateService epicUpdateService)
    {
        _epicRepository = epicRepository;
        _epicUpdateService = epicUpdateService;
    }

    public async Task HandleAsync(UpdateFinalEpic command)
    {
        var epic = await _epicRepository.GetEpicAsync<FinalEpic>(command.Id) ?? throw new EpicDoesNotExistException();

        await _epicUpdateService.UpdateFinalEpicForRestrictedJobTitles(_epicRepository, epic, command.Name, command.Status, command.Description, command.AcceptanceCriteria, JobTitle.BusinessAnalyst);
    }
}
