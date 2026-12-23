using AgileBoard.Application.Abstractions;

namespace AgileBoard.Application.Commands;

public record DeleteEpic(Guid? EpicId) : ICommand;