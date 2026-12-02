using SistemaBiblioteca.Models;

namespace SistemaBiblioteca.Repositories;

/// <summary>Contrato de las operaciones que modifican varias tablas dentro de una transacción.</summary>
public interface IPrestamoTransacciones
{
    /// <summary>Inserta el préstamo y marca el libro como no disponible en UNA transacción.</summary>
    long RegistrarPrestamo(Prestamo prestamo);

    /// <summary>Marca el préstamo como Devuelto y el libro como disponible en UNA transacción.</summary>
    void RegistrarDevolucion(long prestamoId, DateTime fechaDevolucion);
}
