using System.Windows;
using RestauranteGestion.ViewModels;

namespace RestauranteGestion.Views;

public partial class MainWindow : Window
{
    public MainWindow(string usuario)
    {
        InitializeComponent();
        var vm = new MainViewModel(usuario);

        vm.CerrarSesionSolicitado += () =>
        {
            var login = new LoginWindow();
            Application.Current.MainWindow = login;
            login.Show();
            Close();
        };
        vm.AcercaDeSolicitado += () => new AcercaDeWindow { Owner = this }.ShowDialog();

        DataContext = vm;
    }
}
