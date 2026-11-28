using System.Collections.ObjectModel;
using RestauranteGestion.Data;
using RestauranteGestion.Models;
using RestauranteGestion.Services;

namespace RestauranteGestion.ViewModels;

public class PedidosViewModel : ViewModelBase
{
    private readonly PedidoRepository _repo = new();
    private readonly ClienteRepository _clientesRepo = new();
    private readonly PlatoRepository _platosRepo = new();

    private Pedido? _seleccionado;
    private int _formId;
    private string _nombre = "";
    private DateTime? _fecha = DateTime.Today;
    private int? _clienteId;
    private int? _empleadoId;
    private string _mensaje = "";

    private Plato? _platoSeleccionado;
    private DetallePedido? _lineaSeleccionada;
    private string _cantidadTexto = "1";
    private string _mensajeLinea = "";

    public ObservableCollection<Pedido> Pedidos { get; } = new();
    public ObservableCollection<Cliente> Clientes { get; } = new();      // ComboBox (FK)
    public ObservableCollection<Empleado> Empleados { get; } = new();    // ComboBox (FK)
    public ObservableCollection<Plato> Platos { get; } = new();          // ListBox
    public ObservableCollection<DetallePedido> Lineas { get; } = new(); // DataGrid de líneas

    public Pedido? PedidoSeleccionado
    {
        get => _seleccionado;
        set
        {
            if (Set(ref _seleccionado, value) && value != null)
            {
                FormId = value.IdPedido;
                Nombre = value.Nombre;
                Fecha = value.FechaPedido;
                ClienteId = value.IdCliente;
                EmpleadoId = value.IdEmpleado;
                Mensaje = ""; MensajeLinea = "";
                CargarLineas();
            }
        }
    }

    public int FormId
    {
        get => _formId;
        set { Set(ref _formId, value); OnPropertyChanged(nameof(Titulo)); OnPropertyChanged(nameof(HayPedidoGuardado)); }
    }
    public string Nombre { get => _nombre; set => Set(ref _nombre, value); }
    public DateTime? Fecha { get => _fecha; set => Set(ref _fecha, value); }
    public int? ClienteId { get => _clienteId; set => Set(ref _clienteId, value); }
    public int? EmpleadoId { get => _empleadoId; set => Set(ref _empleadoId, value); }
    public string Mensaje { get => _mensaje; set => Set(ref _mensaje, value); }
    public string Titulo => FormId == 0 ? "Nuevo pedido" : $"Editando pedido #{FormId}";
    public bool HayPedidoGuardado => FormId != 0;

    public Plato? PlatoSeleccionado { get => _platoSeleccionado; set => Set(ref _platoSeleccionado, value); }
    public DetallePedido? LineaSeleccionada { get => _lineaSeleccionada; set => Set(ref _lineaSeleccionada, value); }
    public string CantidadTexto { get => _cantidadTexto; set => Set(ref _cantidadTexto, value); }
    public string MensajeLinea { get => _mensajeLinea; set => Set(ref _mensajeLinea, value); }

    public RelayCommand NuevoCommand { get; }
    public RelayCommand GuardarCommand { get; }
    public RelayCommand EliminarCommand { get; }
    public RelayCommand AnadirLineaCommand { get; }
    public RelayCommand QuitarLineaCommand { get; }

    public PedidosViewModel()
    {
        NuevoCommand = new RelayCommand(Nuevo);
        GuardarCommand = new RelayCommand(Guardar);
        EliminarCommand = new RelayCommand(Eliminar, () => PedidoSeleccionado != null);
        AnadirLineaCommand = new RelayCommand(AnadirLinea, () => HayPedidoGuardado);
        QuitarLineaCommand = new RelayCommand(QuitarLinea, () => LineaSeleccionada != null);
        CargarListas();
        Cargar();
    }

    /// <summary>Recarga los desplegables (por si se han creado clientes/platos en otras pestañas).</summary>
    public void CargarListas()
    {
        try
        {
            Clientes.Clear(); foreach (var c in _clientesRepo.ObtenerTodos()) Clientes.Add(c);
            Empleados.Clear(); foreach (var e in _repo.ObtenerEmpleados()) Empleados.Add(e);
            Platos.Clear(); foreach (var p in _platosRepo.ObtenerTodos()) Platos.Add(p);
        }
        catch (Exception ex) { Dialogos.Error("No se pudieron cargar las listas:\n" + ex.Message); }
    }

    public void Cargar(int? seleccionarId = null)
    {
        try
        {
            Pedidos.Clear();
            foreach (var p in _repo.ObtenerTodos()) Pedidos.Add(p);
            var sel = seleccionarId == null ? null : Pedidos.FirstOrDefault(p => p.IdPedido == seleccionarId);
            // Se fuerza null primero para que se vuelva a cargar el formulario aunque sea el mismo id
            _seleccionado = null;
            PedidoSeleccionado = sel;
        }
        catch (Exception ex) { Dialogos.Error("No se pudieron cargar los pedidos:\n" + ex.Message); }
    }

    private void CargarLineas()
    {
        Lineas.Clear();
        if (FormId == 0) return;
        foreach (var l in _repo.ObtenerDetalle(FormId)) Lineas.Add(l);
    }

    private void Nuevo()
    {
        PedidoSeleccionado = null;
        FormId = 0; Nombre = ""; Fecha = DateTime.Today; ClienteId = null; EmpleadoId = null;
        Mensaje = ""; MensajeLinea = ""; Lineas.Clear();
    }

    private string? Validar()
    {
        if (string.IsNullOrWhiteSpace(Nombre)) return "El nombre del pedido es obligatorio (ej. Mesa 3).";
        if (Fecha == null) return "Selecciona la fecha del pedido.";
        if (Fecha.Value.Date > DateTime.Today.AddYears(1)) return "La fecha del pedido no es razonable.";
        if (ClienteId == null) return "Selecciona un cliente.";
        if (EmpleadoId == null) return "Selecciona el empleado que atiende el pedido.";
        return null;
    }

    private void Guardar()
    {
        try
        {
            string? error = Validar();
            if (error != null) { Mensaje = error; return; }

            var p = new Pedido
            {
                IdPedido = FormId,
                Nombre = Nombre.Trim(),
                FechaPedido = Fecha!.Value.Date,
                IdCliente = ClienteId!.Value,
                IdEmpleado = EmpleadoId
            };
            int id;
            if (FormId == 0) id = _repo.Insertar(p);
            else { _repo.Actualizar(p); id = FormId; }

            Cargar(id);
            Mensaje = "";
            Dialogos.Info("Pedido guardado. Ya puedes añadir platos.");
        }
        catch (Exception ex) { Dialogos.Error("No se pudo guardar el pedido:\n" + ex.Message); }
    }

    private void Eliminar()
    {
        if (PedidoSeleccionado == null) return;
        if (!Dialogos.Confirmar($"¿Eliminar el pedido «{PedidoSeleccionado.Nombre}»?\n\nPor ON DELETE CASCADE se borrarán también sus líneas y su factura.")) return;
        try
        {
            _repo.Eliminar(PedidoSeleccionado.IdPedido);
            Cargar();
            Nuevo();
        }
        catch (Exception ex) { Dialogos.Error("No se pudo eliminar el pedido:\n" + ex.Message); }
    }

    private void AnadirLinea()
    {
        try
        {
            if (PlatoSeleccionado == null) { MensajeLinea = "Selecciona un plato de la lista."; return; }
            if (!int.TryParse(CantidadTexto.Trim(), out int cantidad)) { MensajeLinea = "La cantidad debe ser un número entero."; return; }
            if (cantidad <= 0) { MensajeLinea = "La cantidad debe ser mayor que 0."; return; }
            if (cantidad > 100) { MensajeLinea = "La cantidad no puede superar 100."; return; }

            _repo.GuardarLinea(FormId, PlatoSeleccionado.IdPlato, cantidad);
            MensajeLinea = "";
            Cargar(FormId);   // refresca líneas y el total del pedido
        }
        catch (Exception ex) { Dialogos.Error("No se pudo guardar la línea:\n" + ex.Message); }
    }

    private void QuitarLinea()
    {
        if (LineaSeleccionada == null) return;
        try
        {
            _repo.EliminarLinea(LineaSeleccionada.IdPedido, LineaSeleccionada.IdPlato);
            Cargar(FormId);
        }
        catch (Exception ex) { Dialogos.Error("No se pudo quitar la línea:\n" + ex.Message); }
    }
}
