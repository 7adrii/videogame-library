using Models;

namespace Service;

public interface IConsolaService {
    Task<List<Consola>> GetAllAsync();
    Task<Consola?> GetByIdAsync(int id);
    Task AddAsync(Consola consola);
    Task UpdateAsync(Consola consola);
    Task DeleteAsync(int id);
}