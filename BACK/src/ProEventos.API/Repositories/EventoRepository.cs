using Microsoft.EntityFrameworkCore;
using ProEventos.API.Data;
using ProEventos.API.Models;

namespace ProEventos.API.Repositories;

public sealed class EventoRepository(DataContext context) : IEventoRepository
{
    public async Task<IReadOnlyList<Evento>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Eventos.AsNoTracking()
            .OrderBy(evento => evento.DataEvento)
            .ToListAsync(cancellationToken);

    public Task<Evento?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        context.Eventos.AsNoTracking()
            .FirstOrDefaultAsync(evento => evento.EventoId == id, cancellationToken);
}
