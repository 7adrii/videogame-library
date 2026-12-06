using Models;
using Repository;

namespace Service;

public class PersonajeService : IPersonajeService {
    private readonly IPersonajeRepository _personajeRepository;

    public PersonajeService(IPersonajeRepository personajeRepository) {
        _personajeRepository = personajeRepository;
    }
    
    public async Task<List<Personaje>> GetAllAsync() {
        return await _personajeRepository.GetAllAsync();
    }

    public async Task<Personaje?> GetByIdAsync(int id) {
        if(id <= 0) {
            throw new ArgumentException("El ID debe ser mayor que cero.");
        }

        return await _personajeRepository.GetByIdAsync(id);
    }

    public async Task AddAsync(Personaje personaje) {
        if(string.IsNullOrWhiteSpace(personaje.Nombre)) {
            throw new ArgumentException("El nombre del personaje no puede estar vacio");
        }

        if(personaje.NivelPoder < 1 || personaje.NivelPoder > 100) {
            throw new ArgumentException("El nivel de poder debe estar entre 1 y 100.");
        }

        await _personajeRepository.AddAsync(personaje);
    }

    public async Task UpdateAsync(Personaje personaje) {
        if (personaje.Id <= 0) {
            throw new ArgumentException("El ID no es valido.");
        }

        if(string.IsNullOrWhiteSpace(personaje.Nombre)) {
            throw new ArgumentException("El nombre del personaje no puede estar vacio.");
        }

        if(personaje.NivelPoder < 1 || personaje.NivelPoder > 100) {
            throw new ArgumentException("El nivel de poder debe estar entre 1 y 100.");
        }

        await _personajeRepository.UpdateAsync(personaje);
    }

    public async Task DeleteAsync(int id) {
        if(id <= 0) {
            throw new ArgumentException("El ID no es valido.");
        }

        await _personajeRepository.DeleteAsync(id);
    }
}