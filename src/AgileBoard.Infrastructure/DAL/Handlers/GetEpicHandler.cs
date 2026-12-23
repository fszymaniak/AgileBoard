using AgileBoard.Application.Abstractions;
using AgileBoard.Application.DTO;
using AgileBoard.Application.Queries;
using AgileBoard.Core.Exceptions;
using AgileBoard.Core.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AgileBoard.Infrastructure.DAL.Handlers;

internal sealed class GetEpicHandler : IQueryHandler<GetEpic, EpicDto>
{
    private readonly AgileBoardDbContext _dbContext;

    public GetEpicHandler(AgileBoardDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<EpicDto> HandleAsync(GetEpic query)
    {
        var epicId = new EpicId(query.EpicId);
        var epic = await _dbContext.Epics
            .AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == epicId);

        return epic?.AsDto() ?? throw new EpicDoesNotExistException();
    }
}
