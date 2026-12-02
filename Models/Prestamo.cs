namespace SistemaBiblioteca.Models;

public class Prestamo
{
    public long Id { get; set; }
    public long LibroId { get; set; }
    public long UsuarioId { get; set; }
    public DateTime FechaPrestamo { get; set; }
    public DateTime FechaLimite { get; set; }
    public DateTime? FechaDevolucion { get; set; }
    public EstadoPrestamo Estado { get; set; } = EstadoPrestamo.Activo;

    public bool EstaVencido =>
        Estado == EstadoPrestamo.Activo && DateTime.Now > FechaLimite;

    public override string ToString() =>
        $"[{Id}] Libro #{LibroId} -> Usuario #{UsuarioId} | Prestado: {FechaPrestamo:yyyy-MM-dd} | " +
        $"Límite: {FechaLimite:yyyy-MM-dd} | Devuelto: {(FechaDevolucion?.ToString("yyyy-MM-dd") ?? "-")} | " +
        $"{Estado}{(EstaVencido ? " (VENCIDO)" : "")}";
}
