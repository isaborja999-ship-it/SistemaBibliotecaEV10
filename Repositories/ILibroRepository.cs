using SistemaBiblioteca.Models;

namespace SistemaBiblioteca.Repositories;

public interface ILibroRepository
{
    long Crear(Libro libro);
    IReadOnlyList<Libro> ObtenerTodos();
    Libro? ObtenerPorId(long id);
    Libro? ObtenerPorIsbn(string isbn);
    bool Actualizar(Libro libro);
    bool Eliminar(long id);

    // KPIs resueltos con ExecuteScalar()
    long Contar();
    long ContarDisponibles();
    double PromedioAnio();
}
