using System.Windows;
using RestauranteGestion.ViewModels;

namespace RestauranteGestion.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        var vm = new LoginViewModel();
        vm.LoginCorrecto += () =>
        {
            var principal = new MainWindow(vm.Usuario.Trim());
            Application.Current.MainWindow = principal;
            principal.Show();
            Close();
        };
        DataContext = vm;
    }
}
