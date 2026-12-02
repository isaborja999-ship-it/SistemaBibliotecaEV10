namespace SistemaBiblioteca.Models;

public class Usuario
{
    public long Id { get; set; }
    public string Documento { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;

    public override string ToString() =>
        $"[{Id}] {Nombre} | Documento: {Documento} | {(Activo ? "Activo" : "Inactivo")}";
}
