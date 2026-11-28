namespace RestauranteFacturacion.Config;

public static class Configuracion
{
    // DEBE coincidir con el nombre de la tubería de la App 1
    public const string NombreTuberia = "RestauranteFacturacionPipe";

    // Reglas de facturación (el precio de la carta ya incluye IVA)
    public const decimal IvaPorcentaje = 10m;          // IVA de hostelería
    public const decimal UmbralDescuento = 50m;        // a partir de este subtotal...
    public const decimal PorcentajeDescuento = 10m;    // ...se aplica este descuento
    public const int CantidadMaximaPorLinea = 100;

    public static readonly string RutaRegistro =
        Path.Combine(AppContext.BaseDirectory, "registro_peticiones.json");
}
