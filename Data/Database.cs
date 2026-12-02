using Microsoft.Data.Sqlite;

namespace SistemaBiblioteca.Data;

/// <summary>
/// Configura la conexión a SQLite (el esquema está en Database.Esquema.cs).
/// El archivo biblioteca.db se guarda en LocalApplicationData del usuario.
/// </summary>
public partial class Database
{
    private readonly string _connectionString;

    public string RutaArchivo { get; }

    public Database(string? rutaArchivo = null)
    {
        RutaArchivo = rutaArchivo ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SistemaBiblioteca",
            "biblioteca.db");

        Directory.CreateDirectory(Path.GetDirectoryName(RutaArchivo)!);

        var builder = new SqliteConnectionStringBuilder
        {
            DataSource = RutaArchivo,
            Mode = SqliteOpenMode.ReadWriteCreate,
            ForeignKeys = true
        };
        _connectionString = builder.ToString();
    }

    /// <summary>Devuelve una conexión ya abierta. Quien la recibe debe liberarla con using.</summary>
    public SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();
            throw;
        }
    }
}
