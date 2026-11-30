using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Threading.Tasks;
using APP1_Proyecto_DIN_PSP.JsonModels;

namespace APP1_Proyecto_DIN_PSP.Data
{
    public static class JsonPipe
    {
        public const string NombrePipe = "PipeRestaurante";

        public static async Task<(RespuestaJson? Respuesta, ErrorJson? Error)> EnviarYRecibirAsync(EnvioJson envio)
        {
            using var cliente = new NamedPipeClientStream(".", NombrePipe, PipeDirection.InOut, PipeOptions.Asynchronous);
            await cliente.ConnectAsync(5000);

            using var reader = new StreamReader(cliente, leaveOpen: true);
            using var writer = new StreamWriter(cliente, leaveOpen: true) { AutoFlush = true };

            await writer.WriteLineAsync(JsonSerializer.Serialize(envio));
            string? linea = await reader.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(linea)) return (null, null);

            if (linea.Contains("detalleError"))
                return (null, JsonSerializer.Deserialize<ErrorJson>(linea));

            return (JsonSerializer.Deserialize<RespuestaJson>(linea), null);
        }
    }
}