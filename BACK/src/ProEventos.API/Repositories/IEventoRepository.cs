using ProEventos.API.Models;

namespace ProEventos.API.Repositories;

public interface IEventoRepository
{
    Task<IReadOnlyList<Evento>> GetAllAsync(CancellationToken cancellationToken);
    Task<Evento?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
