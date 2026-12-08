using Models;
using Repository;

namespace Service;

public class GeneroService : IGeneroService {
    private readonly IGeneroRepository _generoRepository;

    public GeneroService(IGeneroRepository generoRepository) {
        _generoRepository = generoRepository;
    }

    public async Task<List<Genero>> GetAllAsync() {
        return await _generoRepository.GetAllAsync();
    }

    public async Task<Genero?> GetByIdAsync(int id) {
        if(id <= 0) {
            throw new ArgumentException("El ID debe ser mayor que 0");
        }

        return await _generoRepository.GetByIdAsync(id);
    }

    public async Task AddAsync(Genero genero) {
        if(string.IsNullOrWhiteSpace(genero.Nombre)) {
            throw new ArgumentException("El nombre del genero no puede estar vacio");
        }

        await _generoRepository.AddAsync(genero);
    }

    public async Task UpdateAsync(Genero genero) {
        if(genero.Id <= 0) {
            throw new ArgumentException("El ID no es valido");
        }

        if(string.IsNullOrWhiteSpace(genero.Nombre)) {
            throw new ArgumentException("El nombre del genero no puede estar vacio");
        }

        await _generoRepository.UpdateAsync(genero);
    }

    public async Task DeleteAsync(int id) {
        if(id <= 0) {
            throw new ArgumentException("El Id no es valido");
        }

        await _generoRepository.DeleteAsync(id);
    }
}