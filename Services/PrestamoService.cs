using SistemaBiblioteca.Exceptions;
using SistemaBiblioteca.Models;
using SistemaBiblioteca.Repositories;

namespace SistemaBiblioteca.Services;

public class PrestamoService
{
    private readonly IPrestamoRepository _prestamos;
    private readonly IPrestamoTransacciones _transacciones;
    private readonly ILibroRepository _libros;
    private readonly IUsuarioRepository _usuarios;

    public PrestamoService(
        IPrestamoRepository prestamos,
        IPrestamoTransacciones transacciones,
        ILibroRepository libros,
        IUsuarioRepository usuarios)
    {
        _prestamos = prestamos;
        _transacciones = transacciones;
        _libros = libros;
        _usuarios = usuarios;
    }

    // ---------- Operaciones de negocio ----------

    public Prestamo RegistrarPrestamo(long libroId, long usuarioId, int diasPrestamo = 7)
    {
        if (diasPrestamo <= 0)
            throw new DatosInvalidosException("Los días de préstamo deben ser mayores a cero.");

        var libro = _libros.ObtenerPorId(libroId)
            ?? throw new EntidadNoEncontradaException("un libro", libroId);
        var usuario = _usuarios.ObtenerPorId(usuarioId)
            ?? throw new EntidadNoEncontradaException("un usuario", usuarioId);

        if (!libro.Disponible)
            throw new LibroNoDisponibleException(libroId);
        if (!usuario.Activo)
            throw new UsuarioInactivoException(usuarioId);

        var ahora = DateTime.Now;
        var prestamo = new Prestamo
        {
            LibroId = libroId,
            UsuarioId = usuarioId,
            FechaPrestamo = ahora,
            FechaLimite = ahora.AddDays(diasPrestamo),
            Estado = EstadoPrestamo.Activo
        };

        // Una sola transacción: INSERT préstamo + UPDATE libro
        _transacciones.RegistrarPrestamo(prestamo);
        return prestamo;
    }

    public void RegistrarDevolucion(long prestamoId)
    {
        // Una sola transacción: UPDATE préstamo + UPDATE libro
        _transacciones.RegistrarDevolucion(prestamoId, DateTime.Now);
    }

    public void Eliminar(long prestamoId)
    {
        var prestamo = _prestamos.ObtenerPorId(prestamoId)
            ?? throw new EntidadNoEncontradaException("un préstamo", prestamoId);

        if (prestamo.Estado == EstadoPrestamo.Activo)
            throw new BibliotecaException(
                "No se puede eliminar un préstamo activo. Registre primero la devolución.");

        _prestamos.Eliminar(prestamoId);
    }

    // ---------- Consultas ----------

    public IReadOnlyList<Prestamo> ObtenerTodos() => _prestamos.ObtenerTodos();

    public IEnumerable<Prestamo> BuscarPorEstado(EstadoPrestamo estado) =>
        _prestamos.ObtenerTodos().Where(p => p.Estado == estado);

    public IEnumerable<Prestamo> ObtenerVencidos() =>
        _prestamos.ObtenerTodos().Where(p => p.EstaVencido);

    public IEnumerable<Prestamo> OrdenarPorFechaLimite() =>
        _prestamos.ObtenerTodos().OrderBy(p => p.FechaLimite);

    public IEnumerable<Prestamo> OrdenarPorFechaPrestamoDesc() =>
        _prestamos.ObtenerTodos().OrderByDescending(p => p.FechaPrestamo);

    // ---------- KPIs ----------

    public long TotalPrestamos() => _prestamos.Contar();
    public long TotalActivos() => _prestamos.ContarActivos();
    public int TotalVencidos() => ObtenerVencidos().Count();
}
