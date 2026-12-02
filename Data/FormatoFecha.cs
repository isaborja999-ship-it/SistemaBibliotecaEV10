using System.Globalization;

namespace SistemaBiblioteca.Data;

/// <summary>Conversión de fechas hacia/desde TEXT en formato ISO 8601.</summary>
public static class FormatoFecha
{
    private const string Formato = "yyyy-MM-ddTHH:mm:ss";

    public static string AIso(DateTime fecha) =>
        fecha.ToString(Formato, CultureInfo.InvariantCulture);

    public static DateTime DesdeIso(string texto) =>
        DateTime.ParseExact(texto, Formato, CultureInfo.InvariantCulture);
}
