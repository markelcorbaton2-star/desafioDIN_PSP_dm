using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using APP2_Facturacion_PSP.JsonModels;

namespace APP2_Facturacion_PSP.Data
{
    public static class JsonPipe
    {
        public const string NombrePipe = "PipeRestaurante";
        private static readonly JsonSerializerOptions OpcionesJson = new() { WriteIndented = true };

        public static string RutaRegistro => Path.Combine(AppContext.BaseDirectory, "registro_peticiones.json");

        public static List<PeticionRegistro> CargarRegistro()
        {
            if (!File.Exists(RutaRegistro)) return new List<PeticionRegistro>();
            return JsonSerializer.Deserialize<List<PeticionRegistro>>(File.ReadAllText(RutaRegistro)) ?? new List<PeticionRegistro>();
        }

        public static void GuardarRegistro(IEnumerable<PeticionRegistro> registro)
        {
            File.WriteAllText(RutaRegistro, JsonSerializer.Serialize(registro, OpcionesJson));
        }

        public static async Task EscucharYResponderAsync(
            Func<EnvioJson, (string JsonRespuesta, PeticionRegistro Registro)> procesar,
            Action<PeticionRegistro> onRegistro,
            CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                using var server = new NamedPipeServerStream(NombrePipe, PipeDirection.InOut, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
                await server.WaitForConnectionAsync(ct);

                using var reader = new StreamReader(server, leaveOpen: true);
                using var writer = new StreamWriter(server, leaveOpen: true) { AutoFlush = true };

                string? jsonRecibido = await reader.ReadLineAsync(ct);
                if (string.IsNullOrWhiteSpace(jsonRecibido)) continue;

                EnvioJson? envio = null;
                PeticionRegistro registro;
                string jsonSalida;

                try
                {
                    envio = JsonSerializer.Deserialize<EnvioJson>(jsonRecibido);
                    if (envio == null) throw new InvalidOperationException("JSON vacío");
                    (jsonSalida, registro) = procesar(envio);
                }
                catch (Exception ex)
                {
                    var err = new ErrorJson
                    {
                        idFactura = envio?.idFactura ?? 0,
                        idCliente = envio?.cliente.idCliente ?? 0,
                        idPedido = envio?.pedido.idPedido ?? 0,
                        estado = "Error técnico",
                        campoError = "",
                        detalleError = ex.Message
                    };
                    jsonSalida = JsonSerializer.Serialize(err);
                    registro = new PeticionRegistro
                    {
                        idPeticion = envio?.idFactura ?? 0,
                        fechaHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        tipoOperacion = "Facturación",
                        estadoFinal = "Error técnico",
                        errorTecnico = ex.Message
                    };
                }

                await writer.WriteLineAsync(jsonSalida);
                onRegistro(registro);
            }
        }
    }
}