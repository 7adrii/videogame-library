using Models;

namespace Service;

public interface IPersonajeService {
    Task<List<Personaje>> GetAllAsync();
    Task<Personaje?> GetByIdAsync(int id);
    Task AddAsync(Personaje personaje);
    Task UpdateAsync(Personaje personaje);
    Task DeleteAsync(int id);
}