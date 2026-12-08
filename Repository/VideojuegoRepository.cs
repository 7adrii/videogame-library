using Microsoft.Data.SqlClient;
using Models;

namespace Repository;

public class VideojuegoRepository : IVideojuegoRepository {
    private readonly string _connectionString;

    public VideojuegoRepository(IConfiguration configuration) {
        _connectionString = configuration.GetConnectionString("VideogamesDb") ?? "Not found";
    }

    public async Task<List<Videojuego>> GetAllAsync() {
        var videojuegos = new List<Videojuego>();

        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "select id, nombre, metacritic, precio_salida, tiene_multijugador, fecha_lanzamiento, estudio_id, genero_id from videojuegos";
            
            using (var command = new SqlCommand(query, connection))
            using (var reader = await command.ExecuteReaderAsync()) {
                while (await reader.ReadAsync()) {
                    videojuegos.Add(new Videojuego {
                        Id = reader.GetInt32(0),
                        Nombre = reader.GetString(1),
                        Metacritic = reader.GetInt32(2),
                        PrecioSalida = reader.GetDecimal(3),
                        TieneMultijugador = reader.GetBoolean(4),
                        FechaLanzamiento = reader.GetDateTime(5),
                        EstudioId = reader.GetInt32(6),
                        GeneroId = reader.GetInt32(7)
                    });
                }
            }
        }
        return videojuegos;
    }

    public async Task<Videojuego?> GetByIdAsync(int id) {
        Videojuego? videojuego = null;

        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "select id, nombre, metacritic, precio_salida, tiene_multijugador, fecha_lanzamiento, estudio_id, genero_id from videojuegos where id = @Id";

            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", id);
                using (var reader =await command.ExecuteReaderAsync()) {

                    if (await reader.ReadAsync()) {
                        videojuego = new Videojuego {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Metacritic = reader.GetInt32(2),
                            PrecioSalida = reader.GetDecimal(3),
                            TieneMultijugador = reader.GetBoolean(4),
                            FechaLanzamiento = reader.GetDateTime(5),
                            EstudioId = reader.GetInt32(6),
                            GeneroId = reader.GetInt32(7)
                        };
                    }
                }
            }
        }
        return videojuego;
    }
    public async Task AddAsync(Videojuego videojuego) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = @"insert into videojuegos (nombre, metacritic, precio_salida, tiene_multijugador, fecha_lanzamiento, estudio_id, genero_id) values (@Nombre, @Metacritic, @PrecioSalida, @TieneMultijugador, @FechaLanzamiento, @EstudioId, @GeneroId)";

            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Nombre", videojuego.Nombre);
                command.Parameters.AddWithValue("@Metacritic", videojuego.Metacritic);
                command.Parameters.AddWithValue("@PrecioSalida", videojuego.PrecioSalida);
                command.Parameters.AddWithValue("@TieneMultijugador", videojuego.TieneMultijugador);
                command.Parameters.AddWithValue("@FechaLanzamiento", videojuego.FechaLanzamiento);
                command.Parameters.AddWithValue("@EstudioId", videojuego.EstudioId);
                command.Parameters.AddWithValue("@GeneroId", videojuego.GeneroId);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task UpdateAsync(Videojuego videojuego) {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = @"update videojuegos set nombre = @Nombre, metacritic = @Metacritic, precio_salida = @PrecioSalida, tiene_multijugador = @TieneMultijugador, fecha_lanzamiento = @FechaLanzamiento, estudio_id = @EstudioId, genero_id = @GeneroId where id = @Id";

            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", videojuego.Id);
                command.Parameters.AddWithValue("@Nombre", videojuego.Nombre);
                command.Parameters.AddWithValue("@Metacritic", videojuego.Metacritic);
                command.Parameters.AddWithValue("@PrecioSalida", videojuego.PrecioSalida);
                command.Parameters.AddWithValue("@TieneMultijugador", videojuego.TieneMultijugador);
                command.Parameters.AddWithValue("@FechaLanzamiento", videojuego.FechaLanzamiento);
                command.Parameters.AddWithValue("@EstudioId", videojuego.EstudioId);
                command.Parameters.AddWithValue("@GeneroId", videojuego.GeneroId);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeleteAsync(int id) {
        using (var connection = new SqlConnection(_connectionString)) {
            await connection.OpenAsync();
            string query = "delete from videojuegos where id = @Id";
            using (var command = new SqlCommand(query, connection)) {
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}