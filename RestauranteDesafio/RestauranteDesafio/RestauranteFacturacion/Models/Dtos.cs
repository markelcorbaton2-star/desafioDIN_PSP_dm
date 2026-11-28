using System.Text.Encodings.Web;
using System.Text.Json;

namespace RestauranteFacturacion.Models;

// ===== JSON RECIBIDO de la App 1 =====
public class SolicitudFacturaDto
{
    public string IdPeticion { get; set; } = "";
    public int IdFactura { get; set; }
    public ClienteDto? Cliente { get; set; }
    public PedidoDto? Pedido { get; set; }
    public List<DetalleDto>? Detalle { get; set; }
}

public class ClienteDto
{
    public int IdCliente { get; set; }
    public string Nombre { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Email { get; set; } = "";
}

public class PedidoDto
{
    public int IdPedido { get; set; }
    public string Nombre { get; set; } = "";
    public string FechaPedido { get; set; } = "";
    public EmpleadoDto? Empleado { get; set; }
}

public class EmpleadoDto
{
    public int IdEmpleado { get; set; }
    public string Nombre { get; set; } = "";
    public string Puesto { get; set; } = "";
}

public class DetalleDto
{
    public int IdPlato { get; set; }
    public string Nombre { get; set; } = "";
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
}

// ===== JSON ENVIADO a la App 1 (correcto) =====
public class RespuestaFacturaDto
{
    public string IdPeticion { get; set; } = "";
    public int IdFactura { get; set; }
    public int IdCliente { get; set; }
    public int IdPedido { get; set; }
    public string Estado { get; set; } = Estados.Correcto;
    public List<LineaRespuestaDto> Lineas { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal BaseImponible { get; set; }
    public decimal Iva { get; set; }
    public decimal Total { get; set; }
}

public class LineaRespuestaDto
{
    public int IdPlato { get; set; }
    public string Nombre { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal Precio { get; set; }
    public decimal Importe { get; set; }
}

// ===== JSON ENVIADO a la App 1 (error) =====
public class ErrorFacturaDto
{
    public string IdPeticion { get; set; } = "";
    public int IdFactura { get; set; }
    public int IdCliente { get; set; }
    public int IdPedido { get; set; }
    public string Estado { get; set; } = Estados.ErrorValidacion;
    public string CampoError { get; set; } = "";
    public string DetalleError { get; set; } = "";
}

public static class Estados
{
    public const string Correcto = "Procesada correctamente";
    public const string ErrorValidacion = "Error de validación";
    public const string ErrorTecnico = "Error técnico";
}

public static class Json
{
    private static readonly JsonSerializerOptions Linea = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = false
    };

    /// <summary>Opciones del archivo registro_peticiones.json (legible, con sangría).</summary>
    public static readonly JsonSerializerOptions Archivo = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = true
    };

    public static string Serializar<T>(T objeto) => JsonSerializer.Serialize(objeto, Linea);
    public static T? Deserializar<T>(string json) => JsonSerializer.Deserialize<T>(json, Linea);

    /// <summary>Devuelve el JSON con sangría para mostrarlo en pantalla; si no es JSON, lo deja tal cual.</summary>
    public static string Formatear(string json)
    {
        if (string.IsNullOrWhiteSpace(json)) return "";
        try
        {
            using var doc = JsonDocument.Parse(json);
            return JsonSerializer.Serialize(doc.RootElement, Archivo);
        }
        catch (JsonException) { return json; }
    }
}
