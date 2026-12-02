using Microsoft.Data.Sqlite;
using SistemaBiblioteca.Data;
using SistemaBiblioteca.Models;

namespace SistemaBiblioteca.Repositories;

public class LibroRepository : ILibroRepository
{
    private readonly Database _database;

    public LibroRepository(Database database)
    {
        _database = database;
    }

    public long Crear(Libro libro)
    {
        const string sql = """
            INSERT INTO libros (isbn, titulo, autor, anio, disponible)
            VALUES ($isbn, $titulo, $autor, $anio, $disponible)
            RETURNING id;
            """;
        try
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("$isbn", libro.Isbn);
            command.Parameters.AddWithValue("$titulo", libro.Titulo);
            command.Parameters.AddWithValue("$autor", libro.Autor);
            command.Parameters.AddWithValue("$anio", libro.Anio);
            command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);

            var id = (long)command.ExecuteScalar()!;
            libro.Id = id;
            return id;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ErroresSqlite.CodigoConstraint)
        {
            throw ErroresSqlite.TraducirConstraint(ex, "un libro", "ISBN");
        }
    }

    public IReadOnlyList<Libro> ObtenerTodos()
    {
        const string sql = "SELECT id, isbn, titulo, autor, anio, disponible FROM libros ORDER BY id;";
        var lista = new List<Libro>();

        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        using var reader = command.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearLibro(reader));
        return lista;
    }

    public Libro? ObtenerPorId(long id)
    {
        const string sql = "SELECT id, isbn, titulo, autor, anio, disponible FROM libros WHERE id = $id;";
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearLibro(reader) : null;
    }

    public Libro? ObtenerPorIsbn(string isbn)
    {
        const string sql = "SELECT id, isbn, titulo, autor, anio, disponible FROM libros WHERE isbn = $isbn;";
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.Parameters.AddWithValue("$isbn", isbn);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearLibro(reader) : null;
    }

    public bool Actualizar(Libro libro)
    {
        const string sql = """
            UPDATE libros
            SET isbn = $isbn, titulo = $titulo, autor = $autor, anio = $anio, disponible = $disponible
            WHERE id = $id;
            """;
        try
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("$id", libro.Id);
            command.Parameters.AddWithValue("$isbn", libro.Isbn);
            command.Parameters.AddWithValue("$titulo", libro.Titulo);
            command.Parameters.AddWithValue("$autor", libro.Autor);
            command.Parameters.AddWithValue("$anio", libro.Anio);
            command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);
            return command.ExecuteNonQuery() > 0;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ErroresSqlite.CodigoConstraint)
        {
            throw ErroresSqlite.TraducirConstraint(ex, "un libro", "ISBN");
        }
    }

    public bool Eliminar(long id)
    {
        const string sql = "DELETE FROM libros WHERE id = $id;";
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
            throw ErroresSqlite.TraducirConstraint(ex, "el libro", "ISBN");
        }
    }

    public long Contar()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM libros;";
        return (long)command.ExecuteScalar()!;
    }

    public long ContarDisponibles()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM libros WHERE disponible = $disponible;";
        command.Parameters.AddWithValue("$disponible", 1);
        return (long)command.ExecuteScalar()!;
    }

    public double PromedioAnio()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT AVG(anio) FROM libros;";
        var resultado = command.ExecuteScalar();
        return resultado is null or DBNull ? 0 : Convert.ToDouble(resultado);
    }

    private static Libro MapearLibro(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt64(0),
        Isbn = reader.GetString(1),
        Titulo = reader.GetString(2),
        Autor = reader.GetString(3),
        Anio = reader.GetInt32(4),
        Disponible = reader.GetInt64(5) == 1
    };
}
