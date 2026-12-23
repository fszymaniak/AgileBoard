using AgileBoard.Application.Abstractions;

namespace AgileBoard.Application.Commands;

public record UpdateDraftEpic(Guid Id, string Name) : ICommand;