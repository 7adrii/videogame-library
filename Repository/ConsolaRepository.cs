using Microsoft.Data.SqlClient;
using Models;

namespace Repository;

public class ConsolaRepository : IConsolaRepository {
    private readonly string _connectionString;

    public ConsolaRepository(IConfiguration configuration) {
        _connectionString = configuration.GetConnectionString("VideogamesDb") ?? "Not Found";
    }

    public async Task<List<Consola>> GetAllAsync() {
        var consolas = new List<Consola>();
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "select id, nombre, fabricante from consolas";
            using(var command = new SqlCommand(query, connection))
            using (var reader = await command.ExecuteReaderAsync()) {
                while(await reader.ReadAsync()) {
                    consolas.Add(new Consola {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Fabricante = reader.GetString(2)
                    });
                }
            }
        }
        return consolas;
    }

    public async Task<Consola?> GetByIdAsync(int id) {
        Consola? consola = null;

        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "select id, nombre, fabricante from consolas where id = @Id";
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = await command.ExecuteReaderAsync()) {
                    if(await reader.ReadAsync()) {
                        consola = new Consola {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Fabricante = reader.GetString(2)
                        };
                    }
                }
            }
        }
        return consola;
    }

    public async Task AddAsync(Consola consola) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "insert into consolas (nombre, fabricante) values (@Nombre, @Fabricante)";

            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Nombre", consola.Nombre);
                command.Parameters.AddWithValue("@Fabricante", consola.Fabricante);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task UpdateAsync(Consola consola) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "update consolas set nombre = @Nombre, fabricante = @Fabricante where id = @Id";
            
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", consola.Id);
                command.Parameters.AddWithValue("@Nombre", consola.Nombre);
                command.Parameters.AddWithValue("@Fabricante", consola.Fabricante);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeleteAsync(int id) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "delete from consolas where id = @Id";
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
    }


}