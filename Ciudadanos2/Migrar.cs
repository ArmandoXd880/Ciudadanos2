using Microsoft.Data.SqlClient; 
using System.Text;
namespace Ciudadanos2
{
    public class MigradorSql
    {
        private readonly string _connectionString;

        public MigradorSql(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task MigrarDesdeArchivo(string archivoPath)
        {
            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            if (!File.Exists(archivoPath)) return;
            using var fs = new FileStream(archivoPath, FileMode.Open, FileAccess.Read);
            using var reader = new BinaryReader(fs, Encoding.UTF8);
            while (fs.Position < fs.Length)
            {
                int id = reader.ReadInt32();
                string nombre = new string(reader.ReadChars(50)).TrimEnd();
                int edad = reader.ReadInt32();

                var query = "INSERT INTO Ciudadanos (Id, Nombre, Edad) VALUES (@Id, @Nombre, @Edad)";
                using var command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@Id", id);
                command.Parameters.AddWithValue("@Nombre", nombre);
                command.Parameters.AddWithValue("@Edad", edad);

                try
                {
                    await command.ExecuteNonQueryAsync();
                }
                catch (SqlException)
                {
                    // Si el ID ya existe, ignoramos el error para que siga con el siguiente
                }
            }
        }

        public async Task<List<Ciudadano>> ObtenerDatosDesdeSQL()
        {
            var lista = new List<Ciudadano>();

            using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            string query = "SELECT Id, Nombre, Edad FROM Ciudadanos";
            using var command = new SqlCommand(query, connection);

            using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                lista.Add(new Ciudadano(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetInt32(2)
                ));
            }
            return lista;
        }
    }
}