using Models;
using Repository;

namespace Service {
    public class EstudioService : IEstudioService {
        private readonly IEstudioRepository _estudioRepository;

        public EstudioService(IEstudioRepository estudioRepository) {
            _estudioRepository = estudioRepository;
        }

        public async Task<List<Estudio>> GetAllAsync() {
            return await _estudioRepository.GetAllAsync();
        }

        public async Task<Estudio?> GetByIdAsync(int id) {
            if(id <= 0) {
                throw new ArgumentException("El ID debe ser mayor que cero.");
            }

            return await _estudioRepository.GetByIdAsync(id);
        }

        public async Task AddAsync(Estudio estudio) {
            if(string.IsNullOrWhiteSpace(estudio.Nombre)) {
                throw new ArgumentException("El nombre del estudio no puede estar vacio.");
            }

            if(string.IsNullOrWhiteSpace(estudio.Pais)) {
                throw new ArgumentException("El pais no puede estar vacio.");
            }

            await _estudioRepository.AddAsync(estudio);
        }

        public async Task UpdateAsync(Estudio estudio) {
            if(estudio.Id <= 0) {
                throw new ArgumentException("El ID no es valido para actualizarlo.");
            }

            if(string.IsNullOrWhiteSpace(estudio.Nombre)) {
                throw new ArgumentException("El nombre del estudio no puede estar vacio.");
            }

            await _estudioRepository.UpdateAsync(estudio);
        }

        public async Task DeleteAsync(int id) {
            if(id <= 0) {
                throw new ArgumentException("El ID no es valido para eliminacion.");
            }

            await _estudioRepository.DeleteAsync(id);
        }
    }
}