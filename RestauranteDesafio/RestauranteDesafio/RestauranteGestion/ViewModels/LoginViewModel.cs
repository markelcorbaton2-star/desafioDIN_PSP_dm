using RestauranteGestion.Data;

namespace RestauranteGestion.ViewModels;

public class LoginViewModel : ViewModelBase
{
    private readonly UsuarioRepository _repo = new();
    private string _usuario = "admin";
    private string _contrasena = "";
    private string _mensajeError = "";

    public string Usuario { get => _usuario; set => Set(ref _usuario, value); }
    public string Contrasena { get => _contrasena; set => Set(ref _contrasena, value); }
    public string MensajeError { get => _mensajeError; set => Set(ref _mensajeError, value); }

    public RelayCommand EntrarCommand { get; }

    /// <summary>La ventana se suscribe para abrir la ventana principal.</summary>
    public event Action? LoginCorrecto;

    public LoginViewModel()
    {
        EntrarCommand = new RelayCommand(Entrar);
    }

    private void Entrar()
    {
        MensajeError = "";
        if (string.IsNullOrWhiteSpace(Usuario) || string.IsNullOrEmpty(Contrasena))
        {
            MensajeError = "Introduce usuario y contraseña.";
            return;
        }

        try
        {
            if (_repo.Validar(Usuario.Trim(), Contrasena))
                LoginCorrecto?.Invoke();
            else
                MensajeError = "Usuario o contraseña incorrectos.";
        }
        catch (Exception ex)
        {
            MensajeError = "No se pudo conectar con la base de datos. ¿Está MySQL (XAMPP) encendido y la BD creada?\n" + ex.Message;
        }
    }
}
