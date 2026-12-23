using AgileBoard.Application.Abstractions;
using AgileBoard.Application.DTO;

namespace AgileBoard.Application.Queries;

public record GetEpic(Guid EpicId) : IQuery<EpicDto>;
