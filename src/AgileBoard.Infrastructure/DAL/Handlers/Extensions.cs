using AgileBoard.Application.DTO;
using AgileBoard.Core.Entities;

namespace AgileBoard.Infrastructure.DAL.Handlers;

internal static class Extensions
{
    // Drafts have no status, description or acceptance criteria, so those stay null.
    public static EpicDto AsDto(this Epic epic)
    {
        var finalEpic = epic as FinalEpic;

        return new EpicDto
        {
            Id = epic.Id,
            Name = epic.Name,
            Status = finalEpic?.Status.Value,
            Description = finalEpic?.Description.Value,
            AcceptanceCriteria = finalEpic?.AcceptanceCriteria.Value,
            CreatedDate = epic.CreatedDate
        };
    }
}
