using System.IO.Pipes;
using System.Text;
using System.Text.Json;
using RestauranteGestion.Config;
using RestauranteGestion.Models;

namespace RestauranteGestion.Services;

public class ResultadoEnvio
{
    public bool Correcto { get; set; }
    public RespuestaFacturaDto? Respuesta { get; set; }
    public ErrorFacturaDto? Error { get; set; }
    public string JsonEnviado { get; set; } = "";
    public string JsonRecibido { get; set; } = "";
    /// <summary>Problema de comunicación (App 2 apagada, tubería rota, JSON ilegible...).</summary>
    public string? ErrorTecnico { get; set; }
}

/// <summary>
/// Cliente de la Named Pipe (App 1). Igual que el ejemplo de tuberías (Emisor), pero ASÍNCRONO
/// para no bloquear la interfaz mientras se espera a la App 2.
/// </summary>
public class ClienteTuberia
{
    private static readonly UTF8Encoding Utf8 = new(false);

    public async Task<ResultadoEnvio> EnviarAsync(SolicitudFacturaDto solicitud)
    {
        var resultado = new ResultadoEnvio { JsonEnviado = Json.Serializar(solicitud) };

        try
        {
            // "." = este mismo equipo. El nombre debe coincidir con el del servidor (App 2)
            await using var cliente = new NamedPipeClientStream(".", Configuracion.NombreTuberia,
                PipeDirection.InOut, PipeOptions.Asynchronous);
            await cliente.ConnectAsync(Configuracion.TimeoutConexionMs);

            using var lector = new StreamReader(cliente, Utf8);
            using var escritor = new StreamWriter(cliente, Utf8) { AutoFlush = true };

            // Protocolo: 1 mensaje = 1 línea de JSON
            await escritor.WriteLineAsync(resultado.JsonEnviado);

            using var cts = new CancellationTokenSource(Configuracion.TimeoutRespuestaMs);
            string? linea = await lector.ReadLineAsync(cts.Token);
            if (string.IsNullOrWhiteSpace(linea))
                throw new InvalidDataException("La App 2 no devolvió datos.");

            resultado.JsonRecibido = linea;

            // Miramos el campo "estado" para saber si es la respuesta correcta o un error
            using var doc = JsonDocument.Parse(linea);
            string estado = doc.RootElement.GetProperty("estado").GetString() ?? "";

            if (estado == Json.EstadoCorrecto)
            {
                resultado.Respuesta = Json.Deserializar<RespuestaFacturaDto>(linea);
                resultado.Correcto = resultado.Respuesta != null;
            }
            else
            {
                resultado.Error = Json.Deserializar<ErrorFacturaDto>(linea);
            }
        }
        catch (TimeoutException)
        {
            resultado.ErrorTecnico = "Tiempo de espera agotado. Comprueba que la App 2 (RestauranteFacturacion) está en ejecución.";
        }
        catch (OperationCanceledException)
        {
            resultado.ErrorTecnico = "La App 2 tardó demasiado en responder.";
        }
        catch (IOException ex)
        {
            resultado.ErrorTecnico = $"Se perdió la comunicación con la App 2: {ex.Message}";
        }
        catch (JsonException ex)
        {
            resultado.ErrorTecnico = $"La respuesta de la App 2 no es un JSON válido: {ex.Message}";
        }
        catch (Exception ex)
        {
            resultado.ErrorTecnico = $"Error inesperado: {ex.Message}";
        }

        return resultado;
    }
}
