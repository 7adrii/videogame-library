using Models;

namespace Service; 

public interface IVideojuegoService {
    Task<List<Videojuego>> GetAllAsync();
    Task<Videojuego?> GetByIdAsync(int id);
    Task AddAsync(Videojuego videojuego);
    Task UpdateAsync(Videojuego videojuego);
    Task DeleteAsync(int id);

    // Filtros

    Task<List<Videojuego>> BuscarAsync(string? nombre, int? metacriticMin, string? sortBy, string? order);
    Task<List<Videojuego>> GetByEstudioAsync(int estudioId);
    Task<List<Videojuego>> GetByGeneroAsync(int generoId);

    // Estadisticas.

    Task<double> GetMediaMetacriticAsync();
    Task<decimal> GetPrecioMaximoAsync();
}