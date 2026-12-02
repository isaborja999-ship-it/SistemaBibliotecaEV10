using Microsoft.Data.Sqlite;
using SistemaBiblioteca.Data;
using SistemaBiblioteca.Models;

namespace SistemaBiblioteca.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly Database _database;

    public UsuarioRepository(Database database)
    {
        _database = database;
    }

    public long Crear(Usuario usuario)
    {
        const string sql = """
            INSERT INTO usuarios (documento, nombre, activo)
            VALUES ($documento, $nombre, $activo)
            RETURNING id;
            """;
        try
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("$documento", usuario.Documento);
            command.Parameters.AddWithValue("$nombre", usuario.Nombre);
            command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

            var id = (long)command.ExecuteScalar()!;
            usuario.Id = id;
            return id;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ErroresSqlite.CodigoConstraint)
        {
            throw ErroresSqlite.TraducirConstraint(ex, "un usuario", "documento");
        }
    }

    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        const string sql = "SELECT id, documento, nombre, activo FROM usuarios ORDER BY id;";
        var lista = new List<Usuario>();

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearUsuario(reader));
        return lista;
    }

    public Usuario? ObtenerPorId(long id)
    {
        const string sql = "SELECT id, documento, nombre, activo FROM usuarios WHERE id = $id;";
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearUsuario(reader) : null;
    }

    public Usuario? ObtenerPorDocumento(string documento)
    {
        const string sql = "SELECT id, documento, nombre, activo FROM usuarios WHERE documento = $documento;";
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$documento", documento);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearUsuario(reader) : null;
    }

    public bool Actualizar(Usuario usuario)
    {
        const string sql = """
            UPDATE usuarios
            SET documento = $documento, nombre = $nombre, activo = $activo
            WHERE id = $id;
            """;
        try
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("$id", usuario.Id);
            command.Parameters.AddWithValue("$documento", usuario.Documento);
            command.Parameters.AddWithValue("$nombre", usuario.Nombre);
            command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);
            return command.ExecuteNonQuery() > 0;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ErroresSqlite.CodigoConstraint)
        {
            throw ErroresSqlite.TraducirConstraint(ex, "un usuario", "documento");
        }
    }

    public bool Eliminar(long id)
    {
        const string sql = "DELETE FROM usuarios WHERE id = $id;";
        try
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("$id", id);
            return command.ExecuteNonQuery() > 0;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ErroresSqlite.CodigoConstraint)
        {
            throw ErroresSqlite.TraducirConstraint(ex, "el usuario", "documento");
        }
    }

    public long Contar()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM usuarios;";
        return (long)command.ExecuteScalar()!;
    }

    public long ContarActivos()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM usuarios WHERE activo = $activo;";
        command.Parameters.AddWithValue("$activo", 1);
        return (long)command.ExecuteScalar()!;
    }

    private static Usuario MapearUsuario(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt64(0),
        Documento = reader.GetString(1),
        Nombre = reader.GetString(2),
        Activo = reader.GetInt64(3) == 1
    };
}
