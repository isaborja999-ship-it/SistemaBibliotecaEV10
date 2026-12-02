using SistemaBiblioteca.Exceptions;
using SistemaBiblioteca.Models;
using SistemaBiblioteca.Repositories;

namespace SistemaBiblioteca.Services;

public class LibroService
{
    private readonly ILibroRepository _repositorio;

    public LibroService(ILibroRepository repositorio)
    {
        _repositorio = repositorio;
    }

    // ---------- CRUD con validaciones de negocio ----------

    public Libro Registrar(string isbn, string titulo, string autor, int anio)
    {
        var libro = new Libro
        {
            Isbn = isbn.Trim(),
            Titulo = titulo.Trim(),
            Autor = autor.Trim(),
            Anio = anio,
            Disponible = true
        };
        Validar(libro);
        _repositorio.Crear(libro);
        return libro;
    }

    public IReadOnlyList<Libro> ObtenerTodos() => _repositorio.ObtenerTodos();

    public Libro ObtenerPorId(long id) =>
        _repositorio.ObtenerPorId(id) ?? throw new EntidadNoEncontradaException("un libro", id);

    public void Actualizar(long id, string isbn, string titulo, string autor, int anio)
    {
        var libro = ObtenerPorId(id);
        libro.Isbn = isbn.Trim();
        libro.Titulo = titulo.Trim();
        libro.Autor = autor.Trim();
        libro.Anio = anio;
        Validar(libro);
        _repositorio.Actualizar(libro);
    }

    public void Eliminar(long id)
    {
        if (!_repositorio.Eliminar(id))
            throw new EntidadNoEncontradaException("un libro", id);
    }

    // ---------- Búsquedas (LINQ sobre datos persistidos) ----------

    public Libro? BuscarPorIsbn(string isbn) => _repositorio.ObtenerPorIsbn(isbn.Trim());

    public IEnumerable<Libro> BuscarPorTitulo(string texto) =>
        _repositorio.ObtenerTodos()
            .Where(l => l.Titulo.Contains(texto.Trim(), StringComparison.OrdinalIgnoreCase));

    public IEnumerable<Libro> BuscarPorAutor(string texto) =>
        _repositorio.ObtenerTodos()
            .Where(l => l.Autor.Contains(texto.Trim(), StringComparison.OrdinalIgnoreCase));

    // ---------- Ordenaciones ----------

    public IEnumerable<Libro> OrdenarPorTitulo() =>
        _repositorio.ObtenerTodos().OrderBy(l => l.Titulo, StringComparer.OrdinalIgnoreCase);

    public IEnumerable<Libro> OrdenarPorAnio() =>
        _repositorio.ObtenerTodos().OrderBy(l => l.Anio).ThenBy(l => l.Titulo);

    // ---------- KPIs (ExecuteScalar en el repositorio) ----------

    public long TotalLibros() => _repositorio.Contar();
    public long TotalDisponibles() => _repositorio.ContarDisponibles();
    public double PromedioAnioPublicacion() => _repositorio.PromedioAnio();

    // ---------- Validaciones ----------

    private static void Validar(Libro libro)
    {
        if (string.IsNullOrWhiteSpace(libro.Isbn))
            throw new DatosInvalidosException("El ISBN es obligatorio.");
        if (string.IsNullOrWhiteSpace(libro.Titulo))
            throw new DatosInvalidosException("El título es obligatorio.");
        if (string.IsNullOrWhiteSpace(libro.Autor))
            throw new DatosInvalidosException("El autor es obligatorio.");
        if (libro.Anio <= 0 || libro.Anio > DateTime.Now.Year)
            throw new DatosInvalidosException($"El año debe estar entre 1 y {DateTime.Now.Year}.");
    }
}
