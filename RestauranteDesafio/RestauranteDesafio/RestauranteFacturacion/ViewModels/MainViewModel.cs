using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using RestauranteFacturacion.Models;
using RestauranteFacturacion.Services;

namespace RestauranteFacturacion.ViewModels;

public class MainViewModel : ViewModelBase
{
    private readonly RegistroJsonStore _store = new();
    private readonly ServidorTuberia _servidor = new();
    private readonly ICollectionView _vista;

    private PeticionRegistro? _seleccionada;
    private string _estadoServidor = "Iniciando...";
    private string _filtroEstado = "Todas";

    /// <summary>Historial de peticiones: el DataGrid está enlazado a esta colección.</summary>
    public ObservableCollection<PeticionRegistro> Registro { get; } = new();

    public List<string> Filtros { get; } = new() { "Todas", "Correctas", "Con error" };

    public PeticionRegistro? PeticionSeleccionada { get => _seleccionada; set => Set(ref _seleccionada, value); }
    public string EstadoServidor { get => _estadoServidor; set => Set(ref _estadoServidor, value); }

    public string FiltroEstado
    {
        get => _filtroEstado;
        set { if (Set(ref _filtroEstado, value)) _vista.Refresh(); }
    }

    public int Total => Registro.Count;
    public int Correctas => Registro.Count(r => r.EsCorrecta);
    public int ConError => Registro.Count(r => !r.EsCorrecta);

    public RelayCommand VerDetalleCommand { get; }
    public RelayCommand LimpiarCommand { get; }
    public RelayCommand AcercaDeCommand { get; }
    public RelayCommand SalirCommand { get; }

    public event Action<PeticionRegistro>? DetalleSolicitado;
    public event Action? AcercaDeSolicitado;

    public MainViewModel()
    {
        _vista = CollectionViewSource.GetDefaultView(Registro);
        _vista.Filter = o => o is PeticionRegistro p && FiltroEstado switch
        {
            "Correctas" => p.EsCorrecta,
            "Con error" => !p.EsCorrecta,
            _ => true
        };

        Registro.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(Total));
            OnPropertyChanged(nameof(Correctas));
            OnPropertyChanged(nameof(ConError));
        };

        VerDetalleCommand = new RelayCommand(() => { if (PeticionSeleccionada != null) DetalleSolicitado?.Invoke(PeticionSeleccionada); },
                                             () => PeticionSeleccionada != null);
        LimpiarCommand = new RelayCommand(Limpiar, () => Registro.Count > 0);
        AcercaDeCommand = new RelayCommand(() => AcercaDeSolicitado?.Invoke());
        SalirCommand = new RelayCommand(() => Application.Current.Shutdown());

        _servidor.EstadoCambiado += AlCambiarEstado;
        _servidor.PeticionProcesada += AlProcesarPeticion;
    }

    /// <summary>Carga el JSON guardado (al abrir la app) y arranca el servidor de la tubería.</summary>
    public async Task InicializarAsync()
    {
        try
        {
            var guardadas = await _store.CargarAsync();
            foreach (var r in guardadas.OrderByDescending(r => r.FechaRecepcion))
                Registro.Add(r);
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo leer el registro de peticiones:\n" + ex.Message, "Aviso");
        }
        _servidor.Iniciar();
    }

    public void Detener() => _servidor.Detener();

    // ===== Estos dos métodos se ejecutan en el HILO del servidor: hay que usar el Dispatcher =====
    private void AlCambiarEstado(string texto)
    {
        var dispatcher = Application.Current?.Dispatcher;
        if (dispatcher == null) return;
        _ = dispatcher.InvokeAsync(() => EstadoServidor = texto);
    }

    private async void AlProcesarPeticion(PeticionRegistro peticion)
    {
        try
        {
            var dispatcher = Application.Current?.Dispatcher;
            if (dispatcher == null) return;

            List<PeticionRegistro> copia = new();
            await dispatcher.InvokeAsync(() =>
            {
                Registro.Insert(0, peticion);       // la UI solo se toca desde su propio hilo
                PeticionSeleccionada = peticion;
                copia = Registro.ToList();
            });

            await _store.GuardarAsync(copia);       // escritura del JSON, fuera del hilo de la UI
        }
        catch (Exception ex)
        {
            AlCambiarEstado("Error al guardar el registro: " + ex.Message);
        }
    }

    private async void Limpiar()
    {
        if (MessageBox.Show("¿Borrar todo el registro de peticiones?", "Confirmar",
                MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        Registro.Clear();
        try { await _store.GuardarAsync(new List<PeticionRegistro>()); }
        catch (Exception ex) { MessageBox.Show("No se pudo guardar el archivo:\n" + ex.Message); }
    }
}
