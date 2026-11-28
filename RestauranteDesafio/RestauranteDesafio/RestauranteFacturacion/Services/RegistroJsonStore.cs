using System.Text.Json;
using RestauranteFacturacion.Config;
using RestauranteFacturacion.Models;

namespace RestauranteFacturacion.Services;

/// <summary>Lee y escribe el registro de peticiones en un archivo JSON.</summary>
public class RegistroJsonStore
{
    private readonly SemaphoreSlim _bloqueo = new(1, 1);

    public async Task<List<PeticionRegistro>> CargarAsync()
    {
        if (!File.Exists(Configuracion.RutaRegistro)) return new List<PeticionRegistro>();
        try
        {
            await using var fs = File.OpenRead(Configuracion.RutaRegistro);
            return await JsonSerializer.DeserializeAsync<List<PeticionRegistro>>(fs, Json.Archivo)
                   ?? new List<PeticionRegistro>();
        }
        catch (JsonException)
        {
            return new List<PeticionRegistro>();   // archivo corrupto: se empieza de cero
        }
    }

    public async Task GuardarAsync(List<PeticionRegistro> registros)
    {
        await _bloqueo.WaitAsync();   // evita que dos guardados escriban a la vez
        try
        {
            string texto = JsonSerializer.Serialize(registros, Json.Archivo);
            await File.WriteAllTextAsync(Configuracion.RutaRegistro, texto);
        }
        finally { _bloqueo.Release(); }
    }
}
