using System.Text.Json.Serialization;

namespace RestauranteFacturacion.Models;

/// <summary>Una fila del registro de peticiones (se guarda en registro_peticiones.json).</summary>
public class PeticionRegistro
{
    public string IdPeticion { get; set; } = "";
    public int IdFactura { get; set; }
    public DateTime FechaRecepcion { get; set; }
    public string TipoOperacion { get; set; } = "";
    public string EstadoFinal { get; set; } = "";
    public string ErrorTecnico { get; set; } = "";
    public string CampoError { get; set; } = "";
    public string DetalleError { get; set; } = "";
    public string JsonRecibido { get; set; } = "";
    public string JsonEnviado { get; set; } = "";

    [JsonIgnore] public bool EsCorrecta => EstadoFinal == Estados.Correcto;
    [JsonIgnore] public string JsonRecibidoBonito => Json.Formatear(JsonRecibido);
    [JsonIgnore] public string JsonEnviadoBonito => Json.Formatear(JsonEnviado);
}
