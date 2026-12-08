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

    // Filtros

    public async Task<List<Videojuego>> BuscarAsync(string? nombre, int? metacriticMin, string? sortBy, string? order) {
        var lista = await _videojuegoRepository.GetAllAsync();

        if(!string.IsNullOrWhiteSpace(nombre)) {
            lista = lista.Where(videojuego => videojuego.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if(metacriticMin.HasValue) {
            lista = lista.Where(videojuego => videojuego.Metacritic >= metacriticMin.Value).ToList();
        }

        if(sortBy == "metacritic") {
            if(order == "desc") {
                lista = lista.OrderByDescending(videojuego => videojuego.Metacritic).ToList();
            } else {
                lista = lista.OrderBy(videojuego => videojuego.Metacritic).ToList();
            }
        } else if (sortBy == "precio") {
            if(order == "desc") {
                lista = lista.OrderByDescending(videojuego => videojuego.PrecioSalida).ToList();
            } else {
                lista = lista.OrderBy(videojuego => videojuego.PrecioSalida).ToList();
            }
        }

        return lista;
    }

    public async Task<List<Videojuego>> GetByEstudioAsync(int estudioId) {
        if(estudioId <= 0) {
            throw new ArgumentException("El ID del estudio debe ser mayor que 0");
        }

        var lista = await _videojuegoRepository.GetAllAsync();
        return lista.Where(videojuego => videojuego.EstudioId == estudioId).ToList();
    }

    public async Task<List<Videojuego>> GetByGeneroAsync(int generoId) {
        if(generoId <= 0) {
            throw new ArgumentException("El ID del genero debe ser mayor que 0");
        }

        var lista = await _videojuegoRepository.GetAllAsync();
        return lista.Where(videojuego => videojuego.GeneroId == generoId).ToList();
    }

    // Estadisticas

    public async Task<double> GetMediaMetacriticAsync() {
        var lista = await _videojuegoRepository.GetAllAsync();
        if(lista.Count == 0) {
            return 0;
        }

        return lista.Average(videojuego => videojuego.Metacritic);
    }

    public async Task<decimal> GetPrecioMaximoAsync() {
        var lista = await _videojuegoRepository.GetAllAsync();
        if(lista.Count == 0) {
            return 0;
        }

        return lista.Max(videojuego => videojuego.PrecioSalida);
    }
}