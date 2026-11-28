namespace RestauranteGestion.Config;

/// <summary>Valores de configuración de la App 1. Cambia aquí tu usuario/contraseña de MySQL.</summary>
public static class Configuracion
{
    // XAMPP por defecto: usuario root y sin contraseña
    public const string CadenaConexion =
        "Server=localhost;Port=3306;Database=RESTAURANTE;Uid=root;Pwd=;SslMode=None;AllowPublicKeyRetrieval=True;CharSet=utf8mb4;";

    // El nombre de la tubería DEBE coincidir con el de la App 2
    public const string NombreTuberia = "RestauranteFacturacionPipe";

    public const int TimeoutConexionMs = 5000;
    public const int TimeoutRespuestaMs = 10000;
}
