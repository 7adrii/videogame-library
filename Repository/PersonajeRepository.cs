using Microsoft.Data.SqlClient;
using Models;

namespace Repository;

public class PersonajeRepository : IPersonajeRepository {
    private readonly string _connectionString;

    public PersonajeRepository(IConfiguration configuration) {
        _connectionString = configuration.GetConnectionString("VideogamesDb") ?? "Not found";
    }

    public async Task<List<Personaje>> GetAllAsync() {
        var personajes = new List<Personaje>();

        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "select id, nombre, es_jugable, nivel_poder, videojuego_id from personajes";

            using (var command = new SqlCommand(query, connection))
            using (var reader = await command.ExecuteReaderAsync()) {
                while (await reader.ReadAsync()) {
                    personajes.Add(new Personaje {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        EsJugable = reader.GetBoolean(2),
                        NivelPoder = reader.GetInt32(3),
                        VideojuegoId = reader.GetInt32(4)
                    });
                }
            }
        }
        return personajes;
    }

    public async Task<Personaje?> GetByIdAsync(int id) {
        Personaje? personaje = null;

        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "select id, nombre, es_jugable, nivel_poder, videojuego_id from personajes where id = @Id";

            using(var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = await command.ExecuteReaderAsync()) {
                    if(await reader.ReadAsync()) {
                        personaje = new Personaje {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            EsJugable = reader.GetBoolean(2),
                            NivelPoder = reader.GetInt32(3),
                            VideojuegoId = reader.GetInt32(4)
                        };
                    }
                }
            }
        }
        return personaje;
    }

    public async Task AddAsync(Personaje personaje) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "insert into personajes (nombre, es_jugable, nivel_poder, videojuego_id) values (@Nombre, @EsJugable, @NivelPoder, @VideojuegoId)";

            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Nombre", personaje.Nombre);
                command.Parameters.AddWithValue("@EsJugable", personaje.EsJugable);
                command.Parameters.AddWithValue("@NivelPoder", personaje.NivelPoder);
                command.Parameters.AddWithValue("@VideojuegoId", personaje.VideojuegoId);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task UpdateAsync(Personaje personaje) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "update personajes set nombre = @Nombre, es_jugable = @EsJugable, nivel_poder = @NivelPoder, videojuego_id = @VideojuegoId where id =  @Id";

            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", personaje.Id);
                command.Parameters.AddWithValue("@Nombre", personaje.Nombre);
                command.Parameters.AddWithValue("@EsJugable", personaje.EsJugable);
                command.Parameters.AddWithValue("@NivelPoder", personaje.NivelPoder);
                command.Parameters.AddWithValue("@VideojuegoId", personaje.VideojuegoId);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeleteAsync(int id) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "delete from personajes where id = @Id";

            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
    }


}