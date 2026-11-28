namespace RestauranteGestion.Data;

public class UsuarioRepository
{
    /// <summary>La contraseña se compara con SHA2 en MySQL; nunca se guarda en claro.</summary>
    public bool Validar(string usuario, string contrasena)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con,
            "SELECT COUNT(*) FROM Usuarios WHERE usuario = @u AND password_hash = SHA2(@p, 256)", null,
            ("@u", usuario), ("@p", contrasena));
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }
}
