using Models;
using Repository;

namespace Service;

public class ConsolaService : IConsolaService {
    private readonly IConsolaRepository _consolaRepository;

    public ConsolaService(IConsolaRepository consolaRepository) {
        _consolaRepository = consolaRepository;
    }

    public async Task<List<Consola>> GetAllAsync() {
        return await _consolaRepository.GetAllAsync();
    }

    public async Task<Consola?> GetByIdAsync(int id) {
        if(id <= 0) {
            throw new ArgumentException("El ID debe ser mayor que cero.");
        }

        return await _consolaRepository.GetByIdAsync(id);
    }

    public async Task AddAsync(Consola consola) {
        if(string.IsNullOrWhiteSpace(consola.Nombre)) {
            throw new ArgumentException("El nombre de la consola no puede estar vacio.");
        }

        if(string.IsNullOrWhiteSpace(consola.Fabricante)) {
            throw new ArgumentException("El fabricante no puede estar vacio.");
        }

        await _consolaRepository.AddAsync(consola);
    }

    public async Task UpdateAsync(Consola consola) {
        if(consola.Id <= 0) {
            throw new ArgumentException("El Id no es valido.");
        }

        if(string.IsNullOrWhiteSpace(consola.Nombre)) {
            throw new ArgumentException("El nombre de la consola no puede estar vacio.");
        }

        if(string.IsNullOrWhiteSpace(consola.Fabricante)) {
            throw new ArgumentException("El fabricante no puede estar vacio.");
        }

        await _consolaRepository.UpdateAsync(consola);
    }

    public async Task DeleteAsync(int id) {
        if (id <= 0) {
            throw new ArgumentException("El ID no es valido.");
        }

        await _consolaRepository.DeleteAsync(id);
    }
}