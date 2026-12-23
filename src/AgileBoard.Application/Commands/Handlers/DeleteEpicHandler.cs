using AgileBoard.Application.Abstractions;
using AgileBoard.Core.Entities;
using AgileBoard.Core.Exceptions;
using AgileBoard.Core.Repositories;

namespace AgileBoard.Application.Commands.Handlers;

public sealed class DeleteEpicHandler : ICommandHandler<DeleteEpic>
{
    private readonly IEpicRepository _epicRepository;

    public DeleteEpicHandler(IEpicRepository epicRepository)
    {
        _epicRepository = epicRepository;
    }

    public async Task HandleAsync(DeleteEpic command)
    {
        var epic = await _epicRepository.GetEpicAsync<Epic>(command.EpicId) ?? throw new EpicDoesNotExistException();

        await _epicRepository.DeleteEpicAsync(epic);
    }
}
