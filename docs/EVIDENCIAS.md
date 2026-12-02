# Lista de chequeo de evidencias

## Código
- [ ] Carpetas `Data/` y `Repositories/` incorporadas
- [ ] Interfaces e implementaciones para Libro, Usuario y Prestamo
- [ ] Servicios reciben repositorios por constructor
- [ ] Transacciones en préstamo y devolución
- [ ] Manejo de `SqliteException` (código 19) y excepciones personalizadas
- [ ] `dotnet build` sin errores ni advertencias
- [ ] `.gitignore` excluye `bin/`, `obj/` y `*.db`

## Ejecución (capturas de pantalla)
- [ ] Registro de libros, usuarios y préstamos
- [ ] Error controlado por ISBN / documento duplicado
- [ ] Error controlado por libro no disponible
- [ ] Búsquedas, ordenaciones y estadísticas
- [ ] **Antes de reiniciar:** listado de libros / usuarios / préstamos
- [ ] **Después de reiniciar:** el mismo listado (persistencia)
- [ ] Contenido de las tablas en DB Browser for SQLite o `sqlite3`

## Repositorio
- [ ] Ramas `feature/*` con commits claros
- [ ] Pull Requests integrados a `develop`
- [ ] Rama `release/1.1.0` integrada en `main` y `develop`
- [ ] Tag `v1.1.0` en `main`

## Video
- [ ] Publicado en YouTube (no listado o público) con todas las funcionalidades y la persistencia al reiniciar
- [ ] Enlace incluido en la entrega
