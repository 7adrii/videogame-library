using Models;

namespace Repositories;

public interface IEstudioRepository {
    Task<List<Estudio>> GetAllAsync();
    Task<Estudio?> GetByIdAsync(int id);
    Task AddAsync(Estudio estudio);
    Task UpdateAsync(Estudio estudio);
    Task DeleteAsync(int id);
}