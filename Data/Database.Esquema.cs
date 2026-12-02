namespace SistemaBiblioteca.Data;

/// <summary>Inicialización del esquema de la base de datos.</summary>
public partial class Database
{
    /// <summary>Crea las tablas si no existen.</summary>
    public void Initialize()
    {
        const string sql = """
            CREATE TABLE IF NOT EXISTS libros (
                id         INTEGER PRIMARY KEY,
                isbn       TEXT    NOT NULL UNIQUE CHECK(length(trim(isbn)) > 0),
                titulo     TEXT    NOT NULL CHECK(length(trim(titulo)) > 0),
                autor      TEXT    NOT NULL CHECK(length(trim(autor)) > 0),
                anio       INTEGER NOT NULL CHECK(anio > 0),
                disponible INTEGER NOT NULL DEFAULT 1 CHECK(disponible IN (0, 1))
            ) STRICT;

            CREATE TABLE IF NOT EXISTS usuarios (
                id        INTEGER PRIMARY KEY,
                documento TEXT    NOT NULL UNIQUE CHECK(length(trim(documento)) > 0),
                nombre    TEXT    NOT NULL CHECK(length(trim(nombre)) > 0),
                activo    INTEGER NOT NULL DEFAULT 1 CHECK(activo IN (0, 1))
            ) STRICT;

            CREATE TABLE IF NOT EXISTS prestamos (
                id               INTEGER PRIMARY KEY,
                libro_id         INTEGER NOT NULL,
                usuario_id       INTEGER NOT NULL,
                fecha_prestamo   TEXT    NOT NULL,
                fecha_limite     TEXT    NOT NULL,
                fecha_devolucion TEXT,
                estado           TEXT    NOT NULL DEFAULT 'Activo' CHECK(estado IN ('Activo', 'Devuelto')),
                FOREIGN KEY (libro_id)   REFERENCES libros(id),
                FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
            ) STRICT;
            """;

        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
