using System.Windows;
using RestauranteFacturacion.ViewModels;

namespace RestauranteFacturacion.Views;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();

    public MainWindow()
    {
        InitializeComponent();
        _vm.DetalleSolicitado += p => new DetallePeticionWindow(p) { Owner = this }.ShowDialog();
        _vm.AcercaDeSolicitado += () => new AcercaDeWindow { Owner = this }.ShowDialog();
        DataContext = _vm;
    }

    // Al abrir la app se carga el JSON guardado y se arranca el servidor de la tubería
    private async void Window_Loaded(object sender, RoutedEventArgs e) => await _vm.InicializarAsync();

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e) => _vm.Detener();
}
