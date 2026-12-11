using ProEventos.API.Models;
using ProEventos.API.Repositories;

namespace ProEventos.API.Services;

public sealed class EventoService(IEventoRepository repository) : IEventoService
{
    public Task<IReadOnlyList<Evento>> GetAllAsync(CancellationToken cancellationToken) =>
        repository.GetAllAsync(cancellationToken);

    public Task<Evento?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        repository.GetByIdAsync(id, cancellationToken);
}
