using Models;

namespace Repository;

public interface IVideojuegoRepository {
    Task<List<Videojuego>> GetAllAsync();
    Task<Videojuego?> GetByIdAsync(int id);
    Task AddAsync(Videojuego videojuego);
    Task UpdateAsync(Videojuego videojuego);
    Task DeleteAsync(int id);
}