using ProEventos.API.Models;

namespace ProEventos.API.Services;

public interface IEventoService
{
    Task<IReadOnlyList<Evento>> GetAllAsync(CancellationToken cancellationToken);
    Task<Evento?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
