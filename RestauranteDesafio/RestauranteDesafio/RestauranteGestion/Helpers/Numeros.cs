using System.Globalization;

namespace RestauranteGestion.Helpers;

public static class Numeros
{
    private static readonly CultureInfo Es = CultureInfo.GetCultureInfo("es-ES");

    /// <summary>Acepta "9,5" y "9.5".</summary>
    public static bool TryParseDecimal(string? texto, out decimal valor)
    {
        valor = 0;
        if (string.IsNullOrWhiteSpace(texto)) return false;
        return decimal.TryParse(texto.Trim().Replace('.', ','), NumberStyles.Number, Es, out valor);
    }
}
