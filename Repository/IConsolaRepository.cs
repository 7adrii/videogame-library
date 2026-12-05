using Models;

namespace Repository;

public interface IConsolaRepository {
    Task<List<Consola>> GetAllAsync();
    Task<Consola?> GetByIdAsync(int id);
    Task AddAsync(Consola consola);
    Task UpdateAsync(Consola consola);
    Task DeleteAsync(int id);
}