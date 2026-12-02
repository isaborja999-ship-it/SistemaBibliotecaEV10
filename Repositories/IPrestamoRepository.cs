using SistemaBiblioteca.Models;

namespace SistemaBiblioteca.Repositories;

public interface IPrestamoRepository
{
    long Crear(Prestamo prestamo);
    IReadOnlyList<Prestamo> ObtenerTodos();
    Prestamo? ObtenerPorId(long id);
    bool Actualizar(Prestamo prestamo);
    bool Eliminar(long id);

    // KPIs resueltos con ExecuteScalar()
    long Contar();
    long ContarActivos();
}
