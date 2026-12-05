using Models;
using Repository;

namespace Service;

public class VideojuegoService : IVideojuegoService {
    private readonly IVideojuegoRepository _videojuegoRepository;

    public VideojuegoService(IVideojuegoRepository videojuegoRepository) {
        _videojuegoRepository = videojuegoRepository;
    }

    public async Task<List<Videojuego>> GetAllAsync() {
        return await _videojuegoRepository.GetAllAsync();
    }

    public async Task<Videojuego?> GetByIdAsync(int id) {
        if(id <= 0) {
            throw new ArgumentException("El ID debe ser mayor que cero.");
        }

        return await _videojuegoRepository.GetByIdAsync(id);
    }

    public async Task AddAsync(Videojuego videojuego) {
        if(string.IsNullOrWhiteSpace(videojuego.Nombre)) {
            throw new ArgumentException("El nombre no puede estar vacio.");
        }

        if(videojuego.Metacritic < 0 || videojuego.Metacritic > 100) {
            throw new ArgumentException("Metacritic debe estar entre 0 y 100.");
        }

        await _videojuegoRepository.AddAsync(videojuego);
    }

    public async Task UpdateAsync(Videojuego videojuego) {
        if(videojuego.Id <= 0) {
            throw new ArgumentException("El ID no es valido.");
        }

        if(string.IsNullOrWhiteSpace(videojuego.Nombre)) {
            throw new ArgumentException("El nombre no puede estar vacio.");
        }

        await _videojuegoRepository.UpdateAsync(videojuego);
    }

    public async Task DeleteAsync(int id) {
        if(id <= 0) {
            throw new ArgumentException("El ID no es valido.");
        }

        await _videojuegoRepository.DeleteAsync(id);
    }
}