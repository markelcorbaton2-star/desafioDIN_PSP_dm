using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Windows.Data;
using RestauranteGestion.Data;
using RestauranteGestion.Models;
using RestauranteGestion.Services;

namespace RestauranteGestion.ViewModels;

public class ClientesViewModel : ViewModelBase
{
    private readonly ClienteRepository _repo = new();

    private Cliente? _seleccionado;
    private int _formId;
    private string _nombre = "";
    private string _telefono = "";
    private string _email = "";
    private string _mensaje = "";
    private string _filtro = "";

    public ObservableCollection<Cliente> Clientes { get; } = new();
    private readonly ICollectionView _vista;

    public Cliente? ClienteSeleccionado
    {
        get => _seleccionado;
        set
        {
            if (Set(ref _seleccionado, value) && value != null)
            {
                FormId = value.IdCliente;
                Nombre = value.Nombre;
                Telefono = value.Telefono;
                Email = value.Email;
                Mensaje = "";
            }
        }
    }

    public int FormId { get => _formId; set { Set(ref _formId, value); OnPropertyChanged(nameof(Titulo)); } }
    public string Nombre { get => _nombre; set => Set(ref _nombre, value); }
    public string Telefono { get => _telefono; set => Set(ref _telefono, value); }
    public string Email { get => _email; set => Set(ref _email, value); }
    public string Mensaje { get => _mensaje; set => Set(ref _mensaje, value); }
    public string Titulo => FormId == 0 ? "Nuevo cliente" : $"Editando cliente #{FormId}";

    public string Filtro
    {
        get => _filtro;
        set { if (Set(ref _filtro, value)) _vista.Refresh(); }
    }

    public RelayCommand NuevoCommand { get; }
    public RelayCommand GuardarCommand { get; }
    public RelayCommand EliminarCommand { get; }

    public ClientesViewModel()
    {
        _vista = CollectionViewSource.GetDefaultView(Clientes);
        _vista.Filter = o => o is Cliente c &&
            (string.IsNullOrWhiteSpace(Filtro) ||
             c.Nombre.Contains(Filtro, StringComparison.CurrentCultureIgnoreCase) ||
             c.Email.Contains(Filtro, StringComparison.CurrentCultureIgnoreCase) ||
             c.Telefono.Contains(Filtro));

        NuevoCommand = new RelayCommand(Nuevo);
        GuardarCommand = new RelayCommand(Guardar);
        EliminarCommand = new RelayCommand(Eliminar, () => ClienteSeleccionado != null);
        Cargar();
    }

    public void Cargar(int? seleccionarId = null)
    {
        try
        {
            Clientes.Clear();
            foreach (var c in _repo.ObtenerTodos()) Clientes.Add(c);
            ClienteSeleccionado = seleccionarId == null ? null : Clientes.FirstOrDefault(c => c.IdCliente == seleccionarId);
        }
        catch (Exception ex) { Dialogos.Error("No se pudieron cargar los clientes:\n" + ex.Message); }
    }

    private void Nuevo()
    {
        ClienteSeleccionado = null;
        FormId = 0; Nombre = ""; Telefono = ""; Email = ""; Mensaje = "";
    }

    /// <summary>Validación ANTES de guardar. Devuelve el mensaje de error o null si todo es correcto.</summary>
    private string? Validar()
    {
        if (string.IsNullOrWhiteSpace(Nombre)) return "El nombre es obligatorio.";
        if (Nombre.Trim().Length < 3) return "El nombre debe tener al menos 3 caracteres.";
        if (!Regex.IsMatch(Telefono.Trim(), @"^\d{9}$")) return "El teléfono debe tener exactamente 9 dígitos.";

        if (!string.IsNullOrWhiteSpace(Email))
        {
            if (!Regex.IsMatch(Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$")) return "El email no tiene un formato válido.";
            if (_repo.EmailExiste(Email.Trim(), FormId)) return "Ya existe otro cliente con ese email.";
        }
        return null;
    }

    private void Guardar()
    {
        try
        {
            string? error = Validar();
            if (error != null) { Mensaje = error; return; }

            var c = new Cliente { IdCliente = FormId, Nombre = Nombre.Trim(), Telefono = Telefono.Trim(), Email = Email.Trim() };
            int id;
            if (FormId == 0) id = _repo.Insertar(c);
            else { _repo.Actualizar(c); id = FormId; }

            Cargar(id);
            Mensaje = "";
            Dialogos.Info("Cliente guardado correctamente.");
        }
        catch (Exception ex) { Dialogos.Error("No se pudo guardar el cliente:\n" + ex.Message); }
    }

    private void Eliminar()
    {
        if (ClienteSeleccionado == null) return;
        try
        {
            int pedidos = _repo.ContarPedidos(ClienteSeleccionado.IdCliente);
            string aviso = $"¿Eliminar al cliente «{ClienteSeleccionado.Nombre}»?";
            if (pedidos > 0)
                aviso += $"\n\nTiene {pedidos} pedido(s). Por ON DELETE CASCADE se borrarán también sus pedidos, líneas y facturas.";
            if (!Dialogos.Confirmar(aviso)) return;

            _repo.Eliminar(ClienteSeleccionado.IdCliente);
            Cargar();
            Nuevo();
        }
        catch (Exception ex) { Dialogos.Error("No se pudo eliminar el cliente:\n" + ex.Message); }
    }
}
