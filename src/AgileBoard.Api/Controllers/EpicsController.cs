using AgileBoard.Application.Abstractions;
using AgileBoard.Application.Commands;
using AgileBoard.Application.DTO;
using AgileBoard.Application.Queries;
using AgileBoard.Application.Services.Clock;
using Microsoft.AspNetCore.Mvc;

namespace AgileBoard.Api.Controllers;

[ApiController]
[Route("epics")]
public sealed class EpicsController : ControllerBase
{
    private readonly ICommandHandler<CreateFinalEpic> _createFinalEpicHandler;
    private readonly ICommandHandler<CreateDraftEpic> _createDraftEpicHandler;
    private readonly ICommandHandler<UpdateFinalEpic> _updateFinalEpicHandler;
    private readonly ICommandHandler<UpdateDraftEpic> _updateDraftEpicHandler;
    private readonly ICommandHandler<DeleteEpic> _deleteEpicHandler;
    private readonly IQueryHandler<GetEpics, IEnumerable<EpicDto>> _getEpicsHandler;
    private readonly IQueryHandler<GetEpic, EpicDto> _getEpicHandler;
    private readonly IClock _clock;

    public EpicsController(
        ICommandHandler<CreateFinalEpic> createFinalEpicHandler,
        ICommandHandler<CreateDraftEpic> createDraftEpicHandler,
        ICommandHandler<UpdateFinalEpic> updateFinalEpicHandler,
        ICommandHandler<UpdateDraftEpic> updateDraftEpicHandler,
        ICommandHandler<DeleteEpic> deleteEpicHandler,
        IQueryHandler<GetEpics, IEnumerable<EpicDto>> getEpicsHandler,
        IQueryHandler<GetEpic, EpicDto> getEpicHandler,
        IClock clock)
    {
        _createFinalEpicHandler = createFinalEpicHandler;
        _createDraftEpicHandler = createDraftEpicHandler;
        _updateFinalEpicHandler = updateFinalEpicHandler;
        _updateDraftEpicHandler = updateDraftEpicHandler;
        _deleteEpicHandler = deleteEpicHandler;
        _getEpicsHandler = getEpicsHandler;
        _getEpicHandler = getEpicHandler;
        _clock = clock;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EpicDto>>> Get() => Ok(await _getEpicsHandler.HandleAsync(new GetEpics()));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EpicDto>> Get(Guid id) => Ok(await _getEpicHandler.HandleAsync(new GetEpic(id)));

    [HttpPost("final")]
    public async Task<ActionResult> Post(CreateFinalEpic command)
    {
        command = command with { Id = Guid.NewGuid(), Status = "New", CreatedDate = _clock.Current() };
        await _createFinalEpicHandler.HandleAsync(command);

        return CreatedAtAction(nameof(Get), new { id = command.Id }, null);
    }

    [HttpPost("draft")]
    public async Task<ActionResult> Post(CreateDraftEpic command)
    {
        command = command with { Id = Guid.NewGuid(), CreatedDate = _clock.Current() };
        await _createDraftEpicHandler.HandleAsync(command);

        return CreatedAtAction(nameof(Get), new { id = command.Id }, null);
    }

    [HttpPut("final/{id:guid}")]
    public async Task<ActionResult> Put(Guid id, UpdateFinalEpic command)
    {
        await _updateFinalEpicHandler.HandleAsync(command with { Id = id });

        return NoContent();
    }

    [HttpPut("draft/{id:guid}")]
    public async Task<ActionResult> Put(Guid id, UpdateDraftEpic command)
    {
        await _updateDraftEpicHandler.HandleAsync(command with { Id = id });

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        await _deleteEpicHandler.HandleAsync(new DeleteEpic(id));

        return NoContent();
    }
}
