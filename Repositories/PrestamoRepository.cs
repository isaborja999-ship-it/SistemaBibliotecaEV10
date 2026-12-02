using Microsoft.Data.Sqlite;
using SistemaBiblioteca.Data;
using SistemaBiblioteca.Exceptions;
using SistemaBiblioteca.Models;

namespace SistemaBiblioteca.Repositories;

public partial class PrestamoRepository : IPrestamoRepository
{
    private const string ColumnasSelect =
        "id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado";

    private readonly Database _database;

    public PrestamoRepository(Database database)
    {
        _database = database;
    }

    public long Crear(Prestamo prestamo)
    {
        const string sql = """
            INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
            VALUES ($libroId, $usuarioId, $fechaPrestamo, $fechaLimite, $fechaDevolucion, $estado)
            RETURNING id;
            """;
        try
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            AgregarParametros(command, prestamo);
            var id = (long)command.ExecuteScalar()!;
            prestamo.Id = id;
            return id;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ErroresSqlite.CodigoConstraint)
        {
            throw ErroresSqlite.TraducirConstraint(ex, "un préstamo", "identificador");
        }
    }

    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        var lista = new List<Prestamo>();
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {ColumnasSelect} FROM prestamos ORDER BY id;";
        using var reader = command.ExecuteReader();
        while (reader.Read())
            lista.Add(MapearPrestamo(reader));
        return lista;
    }

    public Prestamo? ObtenerPorId(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT {ColumnasSelect} FROM prestamos WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);
        using var reader = command.ExecuteReader();
        return reader.Read() ? MapearPrestamo(reader) : null;
    }

    public bool Actualizar(Prestamo prestamo)
    {
        const string sql = """
            UPDATE prestamos
            SET libro_id = $libroId, usuario_id = $usuarioId, fecha_prestamo = $fechaPrestamo,
                fecha_limite = $fechaLimite, fecha_devolucion = $fechaDevolucion, estado = $estado
            WHERE id = $id;
            """;
        try
        {
            using var connection = _database.GetConnection();
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("$id", prestamo.Id);
            AgregarParametros(command, prestamo);
            return command.ExecuteNonQuery() > 0;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ErroresSqlite.CodigoConstraint)
        {
            throw ErroresSqlite.TraducirConstraint(ex, "un préstamo", "identificador");
        }
    }

    public bool Eliminar(long id)
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM prestamos WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);
        return command.ExecuteNonQuery() > 0;
    }

    // ------------------------------------------------------------------
    // KPIs
    // ------------------------------------------------------------------

    public long Contar()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM prestamos;";
        return (long)command.ExecuteScalar()!;
    }

    public long ContarActivos()
    {
        using var connection = _database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM prestamos WHERE estado = $estado;";
        command.Parameters.AddWithValue("$estado", EstadoPrestamo.Activo.ToString());
        return (long)command.ExecuteScalar()!;
    }

    // ------------------------------------------------------------------
    // Utilidades privadas
    // ------------------------------------------------------------------

    private static void AgregarParametros(SqliteCommand command, Prestamo prestamo)
    {
        command.Parameters.AddWithValue("$libroId", prestamo.LibroId);
        command.Parameters.AddWithValue("$usuarioId", prestamo.UsuarioId);
        command.Parameters.AddWithValue("$fechaPrestamo", FormatoFecha.AIso(prestamo.FechaPrestamo));
        command.Parameters.AddWithValue("$fechaLimite", FormatoFecha.AIso(prestamo.FechaLimite));
        command.Parameters.AddWithValue("$fechaDevolucion",
            prestamo.FechaDevolucion is null ? DBNull.Value : FormatoFecha.AIso(prestamo.FechaDevolucion.Value));
        command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());
    }

    private static Prestamo MapearPrestamo(SqliteDataReader reader) => new()
    {
        Id = reader.GetInt64(0),
        LibroId = reader.GetInt64(1),
        UsuarioId = reader.GetInt64(2),
        FechaPrestamo = FormatoFecha.DesdeIso(reader.GetString(3)),
        FechaLimite = FormatoFecha.DesdeIso(reader.GetString(4)),
        FechaDevolucion = reader.IsDBNull(5) ? null : FormatoFecha.DesdeIso(reader.GetString(5)),
        Estado = Enum.Parse<EstadoPrestamo>(reader.GetString(6))
    };
}
