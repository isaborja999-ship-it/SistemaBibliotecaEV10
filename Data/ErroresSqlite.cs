using Microsoft.Data.Sqlite;
using SistemaBiblioteca.Exceptions;

namespace SistemaBiblioteca.Data;

/// <summary>Traduce errores técnicos de SQLite a excepciones comprensibles.</summary>
public static class ErroresSqlite
{
    /// <summary>Código SQLITE_CONSTRAINT.</summary>
    public const int CodigoConstraint = 19;

    public static BibliotecaException TraducirConstraint(SqliteException ex, string entidad, string campoUnico)
    {
        if (ex.Message.Contains("UNIQUE", StringComparison.OrdinalIgnoreCase))
            return new RegistroDuplicadoException($"Ya existe {entidad} con ese {campoUnico}.", ex);

        if (ex.Message.Contains("FOREIGN KEY", StringComparison.OrdinalIgnoreCase))
            return new BibliotecaException(
                $"Operación rechazada: {entidad} está relacionado con otros registros (préstamos).", ex);

        return new DatosInvalidosException($"Los datos de {entidad} no cumplen las restricciones de la base de datos.");
    }
}
