using IvanDefinitivo.models;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics; // Para ver los errores

public class DatabaseManager
{
    private string connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

    public bool ValidarCredenciales(string usuario, string password)
    {
        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @usuario AND Contraseña = @password";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@password", password);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error de conexión en ValidarCredenciales: {ex.Message}");
            // Si falla la conexión, usar credenciales simuladas
            return (usuario == "ivan" && password == "123456") ||
                   (usuario == "jorge" && password == "jorge123");
        }
    }

    public Usuario ObtenerUsuario(string nombreUsuario)
    {
        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT Id, NombreUsuario, NombreCompleto, NivelJuego, Ciudad, Latitud, Longitud FROM Usuarios WHERE NombreUsuario = @usuario";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@usuario", nombreUsuario);
                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Usuario
                    {
                        Id = (int)reader["Id"],
                        NombreUsuario = reader["NombreUsuario"].ToString(),
                        NombreCompleto = reader["NombreCompleto"].ToString(),
                        NivelJuego = reader["NivelJuego"].ToString(),
                        Ciudad = reader["Ciudad"].ToString(),
                        Latitud = reader["Latitud"] as decimal?,
                        Longitud = reader["Longitud"] as decimal?
                    };
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error de conexión en ObtenerUsuario: {ex.Message}");
            // Datos simulados si falla la conexión
            return new Usuario
            {
                Id = 1,
                NombreUsuario = nombreUsuario,
                NombreCompleto = nombreUsuario == "ivan" ? "Iván Torrano" : "Usuario Simulado",
                NivelJuego = "Intermedio",
                Ciudad = "Pamplona",
                Latitud = 42.812748m,
                Longitud = -1.642645m
            };
        }
        return null;
    }

    public List<Partido> ObtenerPartidosCercanos(decimal latitud, decimal longitud, int limite = 10)
    {
        List<Partido> partidos = new List<Partido>();
        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
    SELECT p.Id, p.Titulo, p.Deporte, p.FechaHora, p.Lugar, p.Latitud, p.Longitud, p.MaxJugadores, p.CreadorId, p.Estado,
           COUNT(pa.UsuarioId) AS ParticipantesActuales
    FROM Partidos p
    LEFT JOIN Participantes pa ON p.Id = pa.PartidoId  -- QUITAR: AND pa.Estado = 'Confirmado'
    WHERE p.Estado = 'Abierto'
    GROUP BY p.Id, p.Titulo, p.Deporte, p.FechaHora, p.Lugar, p.Latitud, p.Longitud, p.MaxJugadores, p.CreadorId, p.Estado
    ORDER BY ABS(p.Latitud - @lat) + ABS(p.Longitud - @lng) ASC
    LIMIT @limite";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@lat", latitud);
                cmd.Parameters.AddWithValue("@lng", longitud);
                cmd.Parameters.AddWithValue("@limite", limite);

                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    partidos.Add(new Partido
                    {
                        Id = Convert.ToInt32(reader["Id"]), // Convertir explícitamente
                        Titulo = reader["Titulo"].ToString(),
                        Deporte = reader["Deporte"].ToString(),
                        FechaHora = (DateTime)reader["FechaHora"],
                        Lugar = reader["Lugar"].ToString(),
                        Latitud = reader["Latitud"] as decimal?,
                        Longitud = reader["Longitud"] as decimal?,
                        MaxJugadores = Convert.ToInt32(reader["MaxJugadores"]), // Convertir explícitamente
                        CreadorId = Convert.ToInt32(reader["CreadorId"]), // Convertir explícitamente
                        Estado = reader["Estado"].ToString(),
                        ParticipantesActuales = Convert.ToInt32(reader["ParticipantesActuales"]) // Convertir explícitamente
                    });
                }

                Debug.WriteLine($"Partidos encontrados en DB: {partidos.Count}");
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error de conexión en ObtenerPartidosCercanos: {ex.Message}");
            Debug.WriteLine("Usando datos simulados...");

            // Datos simulados solo si falla la conexión
            partidos = new List<Partido>
        {
            new Partido
            {
                Id = 1,
                Titulo = "Partido de Tenis en Parque del Retiro",
                Deporte = "Tenis",
                FechaHora = DateTime.Now.AddDays(1).AddHours(16),
                Lugar = "Parque del Retiro, Pista 3",
                Latitud = 42.812748m,
                Longitud = -1.642645m,
                MaxJugadores = 4,
                CreadorId = 1,
                Estado = "Abierto",
                ParticipantesActuales = 2
            },
            new Partido
            {
                Id = 2,
                Titulo = "Pádel en Club Deportivo",
                Deporte = "Pádel",
                FechaHora = DateTime.Now.AddDays(2).AddHours(18),
                Lugar = "Club Deportivo Navarra, Pista 2",
                Latitud = 42.815000m,
                Longitud = -1.640000m,
                MaxJugadores = 4,
                CreadorId = 2,
                Estado = "Abierto",
                ParticipantesActuales = 1
            }
        };
        }
        return partidos;
    }
    public List<Participante> ObtenerParticipantes(int partidoId)
    {
        List<Participante> participantes = new List<Participante>();
        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT pa.Estado, pa.UsuarioId, u.NombreUsuario
                    FROM Participantes pa
                    JOIN Usuarios u ON pa.UsuarioId = u.Id
                    WHERE pa.PartidoId = @partidoId";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@partidoId", partidoId);

                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    participantes.Add(new Participante
                    {
                        UsuarioId = (int)reader["UsuarioId"],
                        Estado = reader["Estado"].ToString(),
                        NombreUsuario = reader["NombreUsuario"].ToString()
                    });
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error en ObtenerParticipantes: {ex.Message}");
            // Datos simulados
            participantes.Add(new Participante { UsuarioId = 1, Estado = "Confirmado", NombreUsuario = "ivan" });
            participantes.Add(new Participante { UsuarioId = 2, Estado = "Espera", NombreUsuario = "jorge" });
        }
        return participantes;
    }

    public bool UnirseAPartido(int partidoId, int usuarioId)
    {
        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                // CAMBIAR 'Espera' por 'Confirmado' para que se cuente inmediatamente
                string query = @"INSERT INTO Participantes (PartidoId, UsuarioId, Estado) VALUES (@partidoId, @usuarioId, 'Confirmado')";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@partidoId", partidoId);
                cmd.Parameters.AddWithValue("@usuarioId", usuarioId);
                cmd.ExecuteNonQuery();
                return true;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error en UnirseAPartido: {ex.Message}");
            return false;
        }
    }

    public bool CrearPartido(string titulo, string deporte, DateTime fechaHora, string lugar, int creadorId, int maxJugadores = 4)
    {
        try
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    INSERT INTO Partidos (Titulo, Deporte, FechaHora, Lugar, Latitud, Longitud, MaxJugadores, CreadorId, Estado) 
                    VALUES (@titulo, @deporte, @fechaHora, @lugar, @latitud, @longitud, @maxJugadores, @creadorId, 'Abierto')";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@titulo", titulo);
                cmd.Parameters.AddWithValue("@deporte", deporte);
                cmd.Parameters.AddWithValue("@fechaHora", fechaHora);
                cmd.Parameters.AddWithValue("@lugar", lugar);
                cmd.Parameters.AddWithValue("@latitud", 42.812748m);
                cmd.Parameters.AddWithValue("@longitud", -1.642645m);
                cmd.Parameters.AddWithValue("@maxJugadores", maxJugadores);
                cmd.Parameters.AddWithValue("@creadorId", creadorId);

                int filasAfectadas = cmd.ExecuteNonQuery();
                Debug.WriteLine($"Partido creado en DB, filas afectadas: {filasAfectadas}");
                return filasAfectadas > 0;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Error al crear partido: {ex.Message}");
            return false;
        }
    }
}