using Microsoft.Data.Sqlite;
using SistemaBiblioteca.Data;
using SistemaBiblioteca.Exceptions;
using SistemaBiblioteca.Models;

namespace SistemaBiblioteca.Repositories;

/// <summary>Operaciones de préstamo y devolución que usan transacciones.</summary>
public partial class PrestamoRepository : IPrestamoTransacciones
{
    // ------------------------------------------------------------------
    // TRANSACCIONES
    // ------------------------------------------------------------------

    public long RegistrarPrestamo(Prestamo prestamo)
    {
        try
        {
            using var connection = _database.GetConnection();
            using var transaction = connection.BeginTransaction();
            try
            {
                // 1. INSERT del préstamo
                long id;
                using (var insertar = connection.CreateCommand())
                {
                    insertar.Transaction = transaction;
                    insertar.CommandText = """
                        INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
                        VALUES ($libroId, $usuarioId, $fechaPrestamo, $fechaLimite, $fechaDevolucion, $estado)
                        RETURNING id;
                        """;
                    AgregarParametros(insertar, prestamo);
                    id = (long)insertar.ExecuteScalar()!;
                }

                // 2. UPDATE del libro (solo si sigue disponible)
                using (var actualizar = connection.CreateCommand())
                {
                    actualizar.Transaction = transaction;
                    actualizar.CommandText =
                        "UPDATE libros SET disponible = 0 WHERE id = $libroId AND disponible = 1;";
                    actualizar.Parameters.AddWithValue("$libroId", prestamo.LibroId);

                    if (actualizar.ExecuteNonQuery() == 0)
                        throw new LibroNoDisponibleException(prestamo.LibroId);
                }

                transaction.Commit();
                prestamo.Id = id;
                return id;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ErroresSqlite.CodigoConstraint)
        {
            throw ErroresSqlite.TraducirConstraint(ex, "el préstamo (libro o usuario inexistente)", "identificador");
        }
    }

    public void RegistrarDevolucion(long prestamoId, DateTime fechaDevolucion)
    {
        using var connection = _database.GetConnection();
        using var transaction = connection.BeginTransaction();
        try
        {
            // 1. Obtener el libro del préstamo (solo si está Activo)
            long libroId;
            using (var consulta = connection.CreateCommand())
            {
                consulta.Transaction = transaction;
                consulta.CommandText =
                    "SELECT libro_id FROM prestamos WHERE id = $id AND estado = $estado;";
                consulta.Parameters.AddWithValue("$id", prestamoId);
                consulta.Parameters.AddWithValue("$estado", EstadoPrestamo.Activo.ToString());

                var resultado = consulta.ExecuteScalar();
                if (resultado is null or DBNull)
                    throw new BibliotecaException(
                        $"El préstamo {prestamoId} no existe o ya fue devuelto.");
                libroId = (long)resultado;
            }

            // 2. Actualizar el préstamo
            using (var actualizarPrestamo = connection.CreateCommand())
            {
                actualizarPrestamo.Transaction = transaction;
                actualizarPrestamo.CommandText = """
                    UPDATE prestamos
                    SET estado = $estado, fecha_devolucion = $fecha
                    WHERE id = $id;
                    """;
                actualizarPrestamo.Parameters.AddWithValue("$estado", EstadoPrestamo.Devuelto.ToString());
                actualizarPrestamo.Parameters.AddWithValue("$fecha", FormatoFecha.AIso(fechaDevolucion));
                actualizarPrestamo.Parameters.AddWithValue("$id", prestamoId);
                actualizarPrestamo.ExecuteNonQuery();
            }

            // 3. Marcar el libro como disponible
            using (var actualizarLibro = connection.CreateCommand())
            {
                actualizarLibro.Transaction = transaction;
                actualizarLibro.CommandText = "UPDATE libros SET disponible = 1 WHERE id = $libroId;";
                actualizarLibro.Parameters.AddWithValue("$libroId", libroId);
                actualizarLibro.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}
