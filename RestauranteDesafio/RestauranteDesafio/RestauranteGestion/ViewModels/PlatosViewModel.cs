using System.Collections.ObjectModel;
using RestauranteGestion.Data;
using RestauranteGestion.Helpers;
using RestauranteGestion.Models;
using RestauranteGestion.Services;

namespace RestauranteGestion.ViewModels;

public class PlatosViewModel : ViewModelBase
{
    private readonly PlatoRepository _repo = new();

    private Plato? _seleccionado;
    private int _formId;
    private string _nombre = "";
    private string _precioTexto = "";
    private string _mensaje = "";

    public ObservableCollection<Plato> Platos { get; } = new();

    public Plato? PlatoSeleccionado
    {
        get => _seleccionado;
        set
        {
            if (Set(ref _seleccionado, value) && value != null)
            {
                FormId = value.IdPlato;
                Nombre = value.Nombre;
                PrecioTexto = value.Precio.ToString("0.00");
                Mensaje = "";
            }
        }
    }

    public int FormId { get => _formId; set { Set(ref _formId, value); OnPropertyChanged(nameof(Titulo)); } }
    public string Nombre { get => _nombre; set => Set(ref _nombre, value); }
    public string PrecioTexto { get => _precioTexto; set => Set(ref _precioTexto, value); }
    public string Mensaje { get => _mensaje; set => Set(ref _mensaje, value); }
    public string Titulo => FormId == 0 ? "Nuevo plato" : $"Editando plato #{FormId}";

    public RelayCommand NuevoCommand { get; }
    public RelayCommand GuardarCommand { get; }
    public RelayCommand EliminarCommand { get; }

    public PlatosViewModel()
    {
        NuevoCommand = new RelayCommand(Nuevo);
        GuardarCommand = new RelayCommand(Guardar);
        EliminarCommand = new RelayCommand(Eliminar, () => PlatoSeleccionado != null);
        Cargar();
    }

    public void Cargar(int? seleccionarId = null)
    {
        try
        {
            Platos.Clear();
            foreach (var p in _repo.ObtenerTodos()) Platos.Add(p);
            PlatoSeleccionado = seleccionarId == null ? null : Platos.FirstOrDefault(p => p.IdPlato == seleccionarId);
        }
        catch (Exception ex) { Dialogos.Error("No se pudieron cargar los platos:\n" + ex.Message); }
    }

    private void Nuevo()
    {
        PlatoSeleccionado = null;
        FormId = 0; Nombre = ""; PrecioTexto = ""; Mensaje = "";
    }

    private string? Validar(out decimal precio)
    {
        precio = 0;
        if (string.IsNullOrWhiteSpace(Nombre)) return "El nombre del plato es obligatorio.";
        if (!Numeros.TryParseDecimal(PrecioTexto, out precio)) return "El precio debe ser un número (ej. 9,50).";
        if (precio <= 0) return "El precio debe ser mayor que 0.";
        if (precio > 999.99m) return "El precio no puede superar 999,99 €.";
        if (_repo.NombreExiste(Nombre.Trim(), FormId)) return "Ya existe un plato con ese nombre.";
        return null;
    }

    private void Guardar()
    {
        try
        {
            string? error = Validar(out decimal precio);
            if (error != null) { Mensaje = error; return; }

            var p = new Plato { IdPlato = FormId, Nombre = Nombre.Trim(), Precio = Math.Round(precio, 2) };
            int id;
            if (FormId == 0) id = _repo.Insertar(p);
            else { _repo.Actualizar(p); id = FormId; }

            Cargar(id);
            Mensaje = "";
            Dialogos.Info("Plato guardado correctamente.");
        }
        catch (Exception ex) { Dialogos.Error("No se pudo guardar el plato:\n" + ex.Message); }
    }

    private void Eliminar()
    {
        if (PlatoSeleccionado == null) return;
        try
        {
            int usos = _repo.ContarUsosEnPedidos(PlatoSeleccionado.IdPlato);
            string aviso = $"¿Eliminar el plato «{PlatoSeleccionado.Nombre}»?";
            if (usos > 0)
                aviso += $"\n\nEstá en {usos} pedido(s). Por ON DELETE CASCADE desaparecerá de esos pedidos.";
            if (!Dialogos.Confirmar(aviso)) return;

            _repo.Eliminar(PlatoSeleccionado.IdPlato);
            Cargar();
            Nuevo();
        }
        catch (Exception ex) { Dialogos.Error("No se pudo eliminar el plato:\n" + ex.Message); }
    }
}
