# Guion del video de YouTube (≈ 8–10 min)

1. **Introducción (30 s):** nombre, ficha y objetivo de la actividad.
2. **Estructura (1 min):** mostrar carpetas `Data/`, `Models/`, `Exceptions/`, `Repositories/`, `Services/`.
3. **Código clave (2 min):**
   - `Database.cs`: cadena de conexión, `GetConnection()`, esquema STRICT.
   - Un repositorio: consulta parametrizada y `MapearLibro`.
   - `PrestamoRepository.RegistrarPrestamo`: transacción con `Commit` / `Rollback`.
4. **Demostración en consola (3 min):**
   - Registrar 3 libros y 2 usuarios.
   - Intentar un ISBN duplicado → mensaje controlado.
   - Registrar un préstamo → el libro pasa a "Prestado".
   - Intentar prestar el mismo libro → `LibroNoDisponibleException`.
   - Búsquedas (ISBN, título, autor, documento, nombre, estado) y ordenaciones.
   - Actualizar y eliminar un registro.
   - Registrar la devolución → el libro vuelve a "Disponible".
   - Estadísticas (KPIs).
5. **Persistencia (1 min):** cerrar con opción 0, ejecutar de nuevo y listar: los datos siguen ahí.
6. **Base de datos (1 min):** abrir `biblioteca.db` en DB Browser for SQLite o `sqlite3` y mostrar las tres tablas.
7. **Git Flow (1 min):** `git log --oneline --graph --all`, PRs cerrados, rama `release/1.1.0` y tag `v1.1.0`.
8. **Cierre (15 s).**
