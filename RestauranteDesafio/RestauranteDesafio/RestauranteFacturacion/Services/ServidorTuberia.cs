using System.IO.Pipes;
using System.Text;
using RestauranteFacturacion.Config;
using RestauranteFacturacion.Models;

namespace RestauranteFacturacion.Services;

/// <summary>
/// Servidor de la Named Pipe (App 2). Se ejecuta en un HILO en segundo plano (Task.Run) para no
/// bloquear la interfaz. Atiende las peticiones de una en una y sigue esperando a la siguiente.
/// Avisa a la ventana mediante eventos; la ventana usa el Dispatcher para actualizar la interfaz.
/// </summary>
public class ServidorTuberia
{
    private static readonly UTF8Encoding Utf8 = new(false);
    private readonly ProcesadorFacturas _procesador = new();
    private CancellationTokenSource? _cts;

    /// <summary>Se dispara (en el hilo secundario) cuando se ha terminado de procesar una petición.</summary>
    public event Action<PeticionRegistro>? PeticionProcesada;

    /// <summary>Texto con lo que está haciendo el servidor.</summary>
    public event Action<string>? EstadoCambiado;

    public void Iniciar()
    {
        _cts = new CancellationTokenSource();
        var token = _cts.Token;
        _ = Task.Run(() => BucleAsync(token));
    }

    public void Detener() => _cts?.Cancel();

    private async Task BucleAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                using var servidor = new NamedPipeServerStream(Configuracion.NombreTuberia, PipeDirection.InOut,
                    1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);

                EstadoCambiado?.Invoke("Esperando conexión de la App 1...");
                await servidor.WaitForConnectionAsync(ct);

                EstadoCambiado?.Invoke("App 1 conectada. Leyendo petición...");
                using var lector = new StreamReader(servidor, Utf8, false, 4096, leaveOpen: true);
                using var escritor = new StreamWriter(servidor, Utf8, 4096, leaveOpen: true) { AutoFlush = true };

                string? json = await lector.ReadLineAsync(ct);

                ResultadoProcesado resultado;
                if (string.IsNullOrWhiteSpace(json))
                {
                    resultado = _procesador.ProcesarVacia();
                }
                else
                {
                    EstadoCambiado?.Invoke("Procesando petición...");
                    await Task.Delay(600, ct);   // simula trabajo para que se vea el estado en pantalla
                    resultado = _procesador.Procesar(json);
                }

                await escritor.WriteLineAsync(resultado.RespuestaJson);
                servidor.WaitForPipeDrain();      // espera a que la App 1 lea la respuesta

                PeticionProcesada?.Invoke(resultado.Registro);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (IOException ex)
            {
                EstadoCambiado?.Invoke($"Conexión perdida: {ex.Message}");
                await Task.Delay(500);
            }
            catch (Exception ex)
            {
                EstadoCambiado?.Invoke($"Error inesperado: {ex.Message}");
                await Task.Delay(500);
            }
        }
        EstadoCambiado?.Invoke("Servidor detenido");
    }
}
