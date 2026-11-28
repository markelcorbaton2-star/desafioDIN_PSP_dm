using System.Text.Encodings.Web;
using System.Text.Json;

namespace RestauranteGestion.Models;

// ===== JSON que se ENVÍA a la App 2 =====
public class SolicitudFacturaDto
{
    public string IdPeticion { get; set; } = "";
    public int IdFactura { get; set; }
    public ClienteDto Cliente { get; set; } = new();
    public PedidoDto Pedido { get; set; } = new();
    public List<DetalleDto> Detalle { get; set; } = new();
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
    public string FechaPedido { get; set; } = "";   // yyyy-MM-dd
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

// ===== JSON que se RECIBE de la App 2 (correcto) =====
public class RespuestaFacturaDto
{
    public string IdPeticion { get; set; } = "";
    public int IdFactura { get; set; }
    public int IdCliente { get; set; }
    public int IdPedido { get; set; }
    public string Estado { get; set; } = "";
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

// ===== JSON que se RECIBE de la App 2 (error) =====
public class ErrorFacturaDto
{
    public string IdPeticion { get; set; } = "";
    public int IdFactura { get; set; }
    public int IdCliente { get; set; }
    public int IdPedido { get; set; }
    public string Estado { get; set; } = "";
    public string CampoError { get; set; } = "";
    public string DetalleError { get; set; } = "";
}

public static class Json
{
    public const string EstadoCorrecto = "Procesada correctamente";

    private static readonly JsonSerializerOptions Opciones = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = false          // una sola línea: así se puede enviar con WriteLine por la tubería
    };

    public static string Serializar<T>(T objeto) => JsonSerializer.Serialize(objeto, Opciones);

    public static T? Deserializar<T>(string json) => JsonSerializer.Deserialize<T>(json, Opciones);
}
