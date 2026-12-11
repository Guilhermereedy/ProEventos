using Microsoft.AspNetCore.Mvc;
using ProEventos.API.Models;
using ProEventos.API.Services;

namespace ProEventos.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class EventosController(IEventoService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<Evento>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<Evento>>> Get(CancellationToken cancellationToken)
    {
        var eventos = await service.GetAllAsync(cancellationToken);

        return Ok(eventos);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<Evento>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Evento>> GetById(int id, CancellationToken cancellationToken)
    {
        var evento = await service.GetByIdAsync(id, cancellationToken);

        return evento is null ? NotFound() : Ok(evento);
    }
}

