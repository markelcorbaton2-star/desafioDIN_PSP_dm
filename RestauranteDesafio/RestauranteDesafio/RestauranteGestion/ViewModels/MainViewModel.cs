using RestauranteGestion.Services;

namespace RestauranteGestion.ViewModels;

public class MainViewModel : ViewModelBase
{
    private int _pestana;

    public string Usuario { get; }
    public ClientesViewModel Clientes { get; } = new();
    public PlatosViewModel Platos { get; } = new();
    public PedidosViewModel Pedidos { get; } = new();
    public FacturacionViewModel Facturacion { get; } = new();

    /// <summary>Al cambiar de pestaña se refrescan los datos que dependen de otras pestañas.</summary>
    public int PestanaSeleccionada
    {
        get => _pestana;
        set
        {
            if (!Set(ref _pestana, value)) return;
            if (value == 2) { Pedidos.CargarListas(); Pedidos.Cargar(); }
            if (value == 3) Facturacion.Cargar();
        }
    }

    public RelayCommand CerrarSesionCommand { get; }
    public RelayCommand SalirCommand { get; }
    public RelayCommand AcercaDeCommand { get; }

    public event Action? CerrarSesionSolicitado;
    public event Action? AcercaDeSolicitado;

    public MainViewModel(string usuario)
    {
        Usuario = usuario;
        CerrarSesionCommand = new RelayCommand(() =>
        {
            if (Dialogos.Confirmar("¿Cerrar la sesión?")) CerrarSesionSolicitado?.Invoke();
        });
        SalirCommand = new RelayCommand(() => System.Windows.Application.Current.Shutdown());
        AcercaDeCommand = new RelayCommand(() => AcercaDeSolicitado?.Invoke());
    }
}
