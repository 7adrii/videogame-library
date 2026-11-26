using Microsoft.Data.SqlClient;
using Models;

namespace Repositories;


public class EstudioRepository : IEstudioRepository {
    private readonly string _connectionString;

    public EstudioRepository(IConfiguration configuracion) {
        _connectionString = configuracion.GetConnectionString("VideogamesDb") ?? "Not found";
    }

    public async Task<List<Estudio>> GetAllAsync() {
        var estudios = new List<Estudio>();
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();

            string query = "select id, nombre, pais, independiente from estudios";
            using (var command = new SqlCommand(query, connection)) {

                using (var reader = await command.ExecuteReaderAsync()) {
                    while (await reader.ReadAsync()) {
                        var estudio = new Estudio {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Pais = reader.GetString(2), 
                            Independiente = reader.GetBoolean(3)
                        };
                        estudios.Add(estudio);
                    }
                }
            }
        }
        return estudios;
    }

    public async Task<Estudio?> GetByIdAsync(int id) {
        Estudio? estudio = null;
        
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();

            string query = "select id, nombre, pais, independiente from estudios where id = @Id";
            
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync()) {
                    if (await reader.ReadAsync()) {
                        estudio = new Estudio {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Pais = reader.GetString(2),
                            Independiente = reader.GetBoolean(3)
                        };
                    }
                }
            }
        }
        return estudio;
    }

    public async Task AddAsync(Estudio estudio) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();

            string query = "insert into estudios (nombre, pais, independiente) values (@Nombre, @Pais, @Independiente)";
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Nombre", estudio.Nombre);
                command.Parameters.AddWithValue("@Pais", estudio.Pais);
                command.Parameters.AddWithValue("@Independiente", estudio.Independiente);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task UpdateAsync(Estudio estudio) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();

            string query = "update estudios set nombre = @Nombre, pais = @Pais, independiente = @Independiente where id = @Id";
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", estudio.Id);
                command.Parameters.AddWithValue("@Nombre", estudio.Nombre);
                command.Parameters.AddWithValue("@Pais", estudio.Pais);
                command.Parameters.AddWithValue("@Independiente", estudio.Independiente);

                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeleteAsync(int id) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();

            string query = "delete from estudios where id = @Id";
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", id);

                await command.ExecuteNonQueryAsync();
            }
        }
    }
}