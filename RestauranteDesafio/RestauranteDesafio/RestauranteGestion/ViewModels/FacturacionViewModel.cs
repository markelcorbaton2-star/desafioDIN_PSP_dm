using System.Collections.ObjectModel;
using RestauranteGestion.Data;
using RestauranteGestion.Models;
using RestauranteGestion.Services;

namespace RestauranteGestion.ViewModels;

public class FacturacionViewModel : ViewModelBase
{
    private readonly FacturaRepository _facturas = new();
    private readonly PedidoRepository _pedidos = new();
    private readonly ClienteRepository _clientes = new();
    private readonly ClienteTuberia _tuberia = new();

    private Factura? _seleccionada;
    private Pedido? _pedidoParaFacturar;
    private bool _simularError;
    private bool _enviando;
    private string _estadoEnvio = "Selecciona una factura y pulsa «Enviar a App 2».";
    private string _jsonEnviado = "";
    private string _jsonRecibido = "";

    public ObservableCollection<Factura> Facturas { get; } = new();
    public ObservableCollection<Pedido> PedidosSinFactura { get; } = new();   // ComboBox
    public ObservableCollection<LineaFactura> Lineas { get; } = new();
    public ObservableCollection<string> Registro { get; } = new();             // ListBox

    public Factura? FacturaSeleccionada
    {
        get => _seleccionada;
        set
        {
            if (Set(ref _seleccionada, value))
            {
                CargarLineas();
                OnPropertyChanged(nameof(TieneFactura));
            }
        }
    }
    public bool TieneFactura => FacturaSeleccionada != null;

    public Pedido? PedidoParaFacturar { get => _pedidoParaFacturar; set => Set(ref _pedidoParaFacturar, value); }
    public bool SimularError { get => _simularError; set => Set(ref _simularError, value); }
    public bool Enviando { get => _enviando; set => Set(ref _enviando, value); }
    public string EstadoEnvio { get => _estadoEnvio; set => Set(ref _estadoEnvio, value); }
    public string JsonEnviado { get => _jsonEnviado; set => Set(ref _jsonEnviado, value); }
    public string JsonRecibido { get => _jsonRecibido; set => Set(ref _jsonRecibido, value); }

    public RelayCommand GenerarFacturaCommand { get; }
    public AsyncRelayCommand EnviarCommand { get; }
    public RelayCommand EliminarCommand { get; }
    public RelayCommand RefrescarCommand { get; }

    public FacturacionViewModel()
    {
        GenerarFacturaCommand = new RelayCommand(GenerarFactura, () => PedidoParaFacturar != null);
        EnviarCommand = new AsyncRelayCommand(EnviarAsync, () => FacturaSeleccionada != null);
        EliminarCommand = new RelayCommand(Eliminar, () => FacturaSeleccionada != null);
        RefrescarCommand = new RelayCommand(() => Cargar(FacturaSeleccionada?.IdFactura));
        Cargar();
    }

    public void Cargar(int? seleccionarId = null)
    {
        try
        {
            Facturas.Clear();
            foreach (var f in _facturas.ObtenerTodas()) Facturas.Add(f);
            PedidosSinFactura.Clear();
            foreach (var p in _pedidos.ObtenerSinFactura()) PedidosSinFactura.Add(p);

            _seleccionada = null;
            FacturaSeleccionada = seleccionarId == null ? null : Facturas.FirstOrDefault(f => f.IdFactura == seleccionarId);
        }
        catch (Exception ex) { Dialogos.Error("No se pudieron cargar las facturas:\n" + ex.Message); }
    }

    private void CargarLineas()
    {
        Lineas.Clear();
        if (FacturaSeleccionada == null) return;
        foreach (var l in _facturas.ObtenerLineas(FacturaSeleccionada.IdFactura)) Lineas.Add(l);
    }

    private void GenerarFactura()
    {
        if (PedidoParaFacturar == null) return;
        try
        {
            int id = _facturas.Crear(PedidoParaFacturar.IdPedido);
            AnadirRegistro($"Factura #{id} creada para el pedido «{PedidoParaFacturar.Nombre}» (pendiente de procesar).");
            PedidoParaFacturar = null;
            Cargar(id);
        }
        catch (Exception ex) { Dialogos.Error("No se pudo generar la factura:\n" + ex.Message); }
    }

    private void Eliminar()
    {
        if (FacturaSeleccionada == null) return;
        if (!Dialogos.Confirmar($"¿Eliminar la factura #{FacturaSeleccionada.IdFactura}? Se borrarán también sus líneas.")) return;
        try
        {
            _facturas.Eliminar(FacturaSeleccionada.IdFactura);
            AnadirRegistro($"Factura #{FacturaSeleccionada.IdFactura} eliminada.");
            Cargar();
        }
        catch (Exception ex) { Dialogos.Error("No se pudo eliminar la factura:\n" + ex.Message); }
    }

    private SolicitudFacturaDto? ConstruirSolicitud(Factura f)
    {
        var pedido = _pedidos.ObtenerPorId(f.IdPedido);
        var cliente = _clientes.ObtenerPorId(f.IdCliente);
        if (pedido == null || cliente == null) return null;

        var empleado = pedido.IdEmpleado == null ? null : _pedidos.ObtenerEmpleado(pedido.IdEmpleado.Value);

        return new SolicitudFacturaDto
        {
            IdPeticion = $"PET-{f.IdFactura}-{DateTime.Now:yyyyMMddHHmmss}",
            IdFactura = f.IdFactura,
            Cliente = new ClienteDto
            {
                IdCliente = cliente.IdCliente, Nombre = cliente.Nombre, Telefono = cliente.Telefono, Email = cliente.Email
            },
            Pedido = new PedidoDto
            {
                IdPedido = pedido.IdPedido,
                Nombre = pedido.Nombre,
                FechaPedido = pedido.FechaPedido.ToString("yyyy-MM-dd"),
                Empleado = empleado == null ? null : new EmpleadoDto
                {
                    IdEmpleado = empleado.IdEmpleado, Nombre = empleado.Nombre, Puesto = empleado.Puesto
                }
            },
            Detalle = _pedidos.ObtenerDetalle(pedido.IdPedido)
                .Select(d => new DetalleDto { IdPlato = d.IdPlato, Nombre = d.PlatoNombre, Precio = d.Precio, Cantidad = d.Cantidad })
                .ToList()
        };
    }

    private async Task EnviarAsync()
    {
        var f = FacturaSeleccionada;
        if (f == null) return;

        try
        {
            var solicitud = ConstruirSolicitud(f);
            if (solicitud == null) { Dialogos.Error("No se encontró el pedido o el cliente de esta factura."); return; }

            // Para poder demostrar el JSON de error sin ensuciar la BD: se manda una cantidad 0
            if (SimularError && solicitud.Detalle.Count > 0)
                solicitud.Detalle[0].Cantidad = 0;

            Enviando = true;
            EstadoEnvio = "Enviando petición a la App 2...";
            AnadirRegistro($"Enviando {solicitud.IdPeticion} (factura #{f.IdFactura})...");

            // await: la interfaz sigue respondiendo mientras la App 2 procesa
            var resultado = await _tuberia.EnviarAsync(solicitud);

            JsonEnviado = resultado.JsonEnviado;
            JsonRecibido = resultado.JsonRecibido;

            if (resultado.ErrorTecnico != null)
            {
                EstadoEnvio = "Error de comunicación";
                AnadirRegistro("ERROR técnico: " + resultado.ErrorTecnico);
                Dialogos.Error(resultado.ErrorTecnico);
            }
            else if (resultado.Correcto && resultado.Respuesta != null)
            {
                // Los datos recibidos de la App 2 se guardan en la base de datos
                _facturas.GuardarProcesada(resultado.Respuesta);
                EstadoEnvio = $"Factura procesada correctamente. Total: {resultado.Respuesta.Total:C2}";
                AnadirRegistro($"OK factura #{f.IdFactura}: total {resultado.Respuesta.Total:C2} guardado en la base de datos.");
            }
            else if (resultado.Error != null)
            {
                _facturas.GuardarError(f.IdFactura, resultado.Error);
                EstadoEnvio = $"{resultado.Error.Estado}: {resultado.Error.CampoError} - {resultado.Error.DetalleError}";
                AnadirRegistro($"RECHAZADA factura #{f.IdFactura}: {resultado.Error.CampoError} - {resultado.Error.DetalleError}");
            }

            string jsonE = JsonEnviado, jsonR = JsonRecibido;
            Cargar(f.IdFactura);
            JsonEnviado = jsonE; JsonRecibido = jsonR;
        }
        catch (Exception ex) { Dialogos.Error("Error al procesar el envío:\n" + ex.Message); }
        finally { Enviando = false; }
    }

    private void AnadirRegistro(string texto) =>
        Registro.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {texto}");
}
