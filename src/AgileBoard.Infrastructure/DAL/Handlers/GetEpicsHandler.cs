using AgileBoard.Application.Abstractions;
using AgileBoard.Application.DTO;
using AgileBoard.Application.Queries;
using Microsoft.EntityFrameworkCore;

namespace AgileBoard.Infrastructure.DAL.Handlers;

internal sealed class GetEpicsHandler : IQueryHandler<GetEpics, IEnumerable<EpicDto>>
{
    private readonly AgileBoardDbContext _dbContext;

    public GetEpicsHandler(AgileBoardDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<EpicDto>> HandleAsync(GetEpics query)
    {
        var epics = await _dbContext.Epics
            .AsNoTracking()
            .ToListAsync();

        return epics.Select(x => x.AsDto()).ToList();
    }
}
