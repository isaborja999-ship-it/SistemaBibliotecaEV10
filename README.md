# Sistema de Biblioteca — Persistencia con SQLite y patrón repositorio

Proyecto en C# (.NET 10) con arquitectura por capas. Sustituye el almacenamiento en `List<T>`
por una base de datos SQLite (`Microsoft.Data.Sqlite`), de modo que los datos se conservan entre ejecuciones.

## Estructura

```
SistemaBiblioteca/
├── Data/            Conexión, esquema (STRICT, PK, FK, CHECK) y utilidades de acceso a datos
│   ├── Database.cs           Conexión (GetConnection)
│   ├── Database.Esquema.cs   Esquema (Initialize)
│   ├── ErroresSqlite.cs      Traduce SqliteException (código 19) a mensajes comprensibles
│   └── FormatoFecha.cs       Fechas ISO 8601 <-> TEXT
├── Models/          Entidades del dominio (Libro, Usuario, Prestamo, EstadoPrestamo)
├── Exceptions/      Excepciones personalizadas de negocio
├── Repositories/    Interfaces + implementaciones SQL (consultas parametrizadas y transacciones)
├── Services/        Reglas de negocio, búsquedas, ordenaciones y KPIs
├── docs/            Guía de Git Flow, guion del video y lista de evidencias
├── Program.cs       Menú de consola
└── SistemaBiblioteca.csproj
```

## Ejecución

```bash
dotnet --version        # debe ser 10.x
dotnet restore
dotnet build
dotnet run
```

La base de datos se crea en `LocalApplicationData/SistemaBiblioteca/biblioteca.db`:

| Sistema | Ruta aproximada |
|---------|-----------------|
| Windows | `C:\Users\<usuario>\AppData\Local\SistemaBiblioteca\biblioteca.db` |
| Linux   | `~/.local/share/SistemaBiblioteca/biblioteca.db` |
| macOS   | `~/Library/Application Support/SistemaBiblioteca/biblioteca.db` |

## Inspeccionar la base de datos

```bash
sqlite3 "<ruta>/biblioteca.db"
.tables
.schema prestamos
SELECT * FROM libros;
SELECT * FROM usuarios;
SELECT * FROM prestamos;
```

## Requisitos cumplidos

| Requisito de la guía | Dónde está |
|---|---|
| `SqliteConnectionStringBuilder` (DataSource, ReadWriteCreate, ForeignKeys) | `Data/Database.cs` |
| `GetConnection()` e `Initialize()` | `Data/Database.cs` y `Data/Database.Esquema.cs` |
| Tablas STRICT con PK, NOT NULL, CHECK, UNIQUE y FK | `Data/Database.Esquema.cs` |
| Patrón repositorio con interfaces | `Repositories/I*Repository.cs (+ IPrestamoTransacciones.cs)` |
| Solo consultas parametrizadas (`AddWithValue`) | `Repositories/*Repository.cs` |
| `ExecuteNonQuery` / `ExecuteReader` / `ExecuteScalar` + `RETURNING id` | `Repositories/*Repository.cs` |
| Métodos de mapeo (`MapearLibro`, `MapearUsuario`, `MapearPrestamo`) | `Repositories/*Repository.cs` |
| Servicios que reciben repositorios por constructor | `Services/*Service.cs` |
| Al menos 2 KPIs con `ExecuteScalar()` | `Contar()`, `ContarActivos()`, `PromedioAnio()` |
| Transacción en préstamo y devolución | `Repositories/PrestamoRepository.Transacciones.cs` |
| `catch (SqliteException ex) when (ex.SqliteErrorCode == 19)` | `Repositories/*` y `Program.cs` |
| Excepciones personalizadas (`LibroNoDisponibleException`, etc.) | `Exceptions/BibliotecaException.cs` |
| Ninguna excepción detiene la app | `Program.Ejecutar(...)` |
