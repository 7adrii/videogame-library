using Models; 

namespace Repository;

public interface IPersonajeRepository {
    Task<List<Personaje>> GetAllAsync();
    Task<Personaje?> GetByIdAsync(int id);
    Task AddAsync(Personaje personaje);
    Task UpdateAsync(Personaje personaje);
    Task DeleteAsync(int id);
}