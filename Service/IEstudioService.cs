using Models;

namespace Service;

public interface IEstudioService {
    Task<List<Estudio>> GetAllAsync();
    Task<Estudio?> GetByIdAsync(int id);
    Task AddAsync(Estudio estudio);
    Task UpdateAsync(Estudio estudio);
    Task DeleteAsync(int id);
}