using System.Globalization;
using System.Text.Json;
using RestauranteFacturacion.Config;
using RestauranteFacturacion.Models;

namespace RestauranteFacturacion.Services;

public class ResultadoProcesado
{
    public PeticionRegistro Registro { get; set; } = new();
    public string RespuestaJson { get; set; } = "";
}

/// <summary>
/// Lógica de la App 2: deserializa, valida y calcula la factura (subtotal, descuento, IVA y total).
/// No toca la interfaz ni la tubería: solo recibe un JSON y devuelve otro JSON.
/// </summary>
public class ProcesadorFacturas
{
    private const string Operacion = "Cálculo de factura";

    public ResultadoProcesado Procesar(string jsonRecibido)
    {
        var registro = new PeticionRegistro
        {
            IdPeticion = "(sin id)",
            FechaRecepcion = DateTime.Now,
            TipoOperacion = Operacion,
            JsonRecibido = jsonRecibido
        };

        // 1) Deserializar
        SolicitudFacturaDto? s;
        try
        {
            s = Json.Deserializar<SolicitudFacturaDto>(jsonRecibido);
        }
        catch (JsonException ex)
        {
            return ErrorTecnico(registro, "json", "El JSON recibido no tiene un formato válido.", ex.Message);
        }
        if (s == null)
            return ErrorTecnico(registro, "json", "El JSON recibido está vacío.", "Deserialización nula");

        registro.IdFactura = s.IdFactura;
        registro.IdPeticion = string.IsNullOrWhiteSpace(s.IdPeticion) ? $"PET-{s.IdFactura}" : s.IdPeticion;

        // 2) Validar
        var fallo = Validar(s);
        if (fallo != null)
        {
            var error = new ErrorFacturaDto
            {
                IdPeticion = registro.IdPeticion,
                IdFactura = s.IdFactura,
                IdCliente = s.Cliente?.IdCliente ?? 0,
                IdPedido = s.Pedido?.IdPedido ?? 0,
                Estado = Estados.ErrorValidacion,
                CampoError = fallo.Value.campo,
                DetalleError = fallo.Value.detalle
            };
            registro.EstadoFinal = Estados.ErrorValidacion;
            registro.CampoError = error.CampoError;
            registro.DetalleError = error.DetalleError;
            registro.JsonEnviado = Json.Serializar(error);
            return new ResultadoProcesado { Registro = registro, RespuestaJson = registro.JsonEnviado };
        }

        // 3) Calcular (cálculos internos de la aplicación)
        var respuesta = Calcular(s, registro.IdPeticion);
        registro.EstadoFinal = Estados.Correcto;
        registro.JsonEnviado = Json.Serializar(respuesta);
        return new ResultadoProcesado { Registro = registro, RespuestaJson = registro.JsonEnviado };
    }

    /// <summary>Se usa cuando llega una línea vacía por la tubería.</summary>
    public ResultadoProcesado ProcesarVacia() =>
        ErrorTecnico(new PeticionRegistro
        {
            IdPeticion = "(sin id)",
            FechaRecepcion = DateTime.Now,
            TipoOperacion = Operacion,
            JsonRecibido = ""
        }, "json", "No se recibió ningún dato.", "Cadena vacía");

    private static (string campo, string detalle)? Validar(SolicitudFacturaDto s)
    {
        if (s.IdFactura <= 0) return ("idFactura", "El id de factura debe ser mayor que 0");

        if (s.Cliente == null) return ("cliente", "Falta el cliente");
        if (s.Cliente.IdCliente <= 0) return ("cliente.idCliente", "El id de cliente debe ser mayor que 0");
        if (string.IsNullOrWhiteSpace(s.Cliente.Nombre)) return ("cliente.nombre", "El nombre del cliente es obligatorio");

        if (s.Pedido == null) return ("pedido", "Falta el pedido");
        if (s.Pedido.IdPedido <= 0) return ("pedido.idPedido", "El id de pedido debe ser mayor que 0");
        if (!DateTime.TryParseExact(s.Pedido.FechaPedido, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out _))
            return ("pedido.fechaPedido", "La fecha debe tener el formato yyyy-MM-dd");

        if (s.Detalle == null || s.Detalle.Count == 0)
            return ("detalle", "La factura debe tener al menos una línea");

        for (int i = 0; i < s.Detalle.Count; i++)
        {
            var d = s.Detalle[i];
            if (d.Cantidad <= 0) return ($"detalle[{i}].cantidad", "La cantidad debe ser mayor que 0");
            if (d.Cantidad > Configuracion.CantidadMaximaPorLinea)
                return ($"detalle[{i}].cantidad", $"La cantidad no puede superar {Configuracion.CantidadMaximaPorLinea}");
            if (d.Precio <= 0) return ($"detalle[{i}].precio", "El precio debe ser mayor que 0");
        }
        return null;
    }

    private static RespuestaFacturaDto Calcular(SolicitudFacturaDto s, string idPeticion)
    {
        var lineas = s.Detalle!.Select(d => new LineaRespuestaDto
        {
            IdPlato = d.IdPlato,
            Nombre = d.Nombre,
            Cantidad = d.Cantidad,
            Precio = d.Precio,
            Importe = Math.Round(d.Precio * d.Cantidad, 2)
        }).ToList();

        decimal subtotal = lineas.Sum(l => l.Importe);
        decimal descuento = subtotal >= Configuracion.UmbralDescuento
            ? Math.Round(subtotal * Configuracion.PorcentajeDescuento / 100m, 2)
            : 0m;
        decimal total = subtotal - descuento;
        // Los precios de la carta llevan el IVA incluido: se desglosa la base imponible
        decimal baseImponible = Math.Round(total / (1 + Configuracion.IvaPorcentaje / 100m), 2);
        decimal iva = total - baseImponible;

        return new RespuestaFacturaDto
        {
            IdPeticion = idPeticion,
            IdFactura = s.IdFactura,
            IdCliente = s.Cliente!.IdCliente,
            IdPedido = s.Pedido!.IdPedido,
            Estado = Estados.Correcto,
            Lineas = lineas,
            Subtotal = subtotal,
            Descuento = descuento,
            BaseImponible = baseImponible,
            Iva = iva,
            Total = total
        };
    }

    private static ResultadoProcesado ErrorTecnico(PeticionRegistro registro, string campo, string detalle, string excepcion)
    {
        var error = new ErrorFacturaDto
        {
            IdPeticion = registro.IdPeticion,
            IdFactura = registro.IdFactura,
            Estado = Estados.ErrorTecnico,
            CampoError = campo,
            DetalleError = detalle
        };
        registro.EstadoFinal = Estados.ErrorTecnico;
        registro.CampoError = campo;
        registro.DetalleError = detalle;
        registro.ErrorTecnico = excepcion;
        registro.JsonEnviado = Json.Serializar(error);
        return new ResultadoProcesado { Registro = registro, RespuestaJson = registro.JsonEnviado };
    }
}
