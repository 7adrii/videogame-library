using Microsoft.Data.SqlClient;
using Models;

namespace Repository;

public class GeneroRepository : IGeneroRepository {
    private readonly string _connectionString;

    public GeneroRepository(IConfiguration configuration) {
        _connectionString = configuration.GetConnectionString("VideogamesDb") ?? "Not found";
    }

    public async Task<List<Genero>> GetAllAsync() {
        var generos = new List<Genero>();

        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "select id, nombre from generos";
            using (var command = new SqlCommand(query, connection))
            using (var reader = await command.ExecuteReaderAsync()) {
                while(await reader.ReadAsync()) {
                    generos.Add(new Genero {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1)
                    });
                }
            }
        }
        return generos;
    }

    public async Task<Genero?> GetByIdAsync(int id) {
        Genero? genero = null;

        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "select id, nombre from generos where id = @Id";
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = await command.ExecuteReaderAsync()) {
                    if(await reader.ReadAsync()) {
                        genero = new Genero {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1)
                        };
                    }
                }
            }
        }
        return genero;
    }

    public async Task AddAsync(Genero genero) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "insert into generos (nombre) values (@Nombre)";
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Nombre", genero.Nombre);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task UpdateAsync(Genero genero) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "update generos set nombre = @Nombre where id = @Id";
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", genero.Id);
                command.Parameters.AddWithValue("@Nombre", genero.Nombre);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeleteAsync(int id) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "delete from generos where id = @Id";
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}