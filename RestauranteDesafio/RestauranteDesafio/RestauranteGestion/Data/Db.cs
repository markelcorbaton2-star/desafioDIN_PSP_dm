using MySql.Data.MySqlClient;
using RestauranteGestion.Config;

namespace RestauranteGestion.Data;

public static class Db
{
    public static MySqlConnection Abrir()
    {
        var con = new MySqlConnection(Configuracion.CadenaConexion);
        con.Open();
        return con;
    }

    /// <summary>Crea un comando con parámetros (siempre parametrizado: evita SQL injection).</summary>
    public static MySqlCommand Comando(MySqlConnection con, string sql, MySqlTransaction? tx = null,
                                       params (string nombre, object? valor)[] parametros)
    {
        var cmd = new MySqlCommand(sql, con, tx);
        foreach (var (nombre, valor) in parametros)
            cmd.Parameters.AddWithValue(nombre, valor ?? DBNull.Value);
        return cmd;
    }

    public static string Texto(this MySqlDataReader r, string columna)
    {
        int i = r.GetOrdinal(columna);
        return r.IsDBNull(i) ? "" : r.GetString(i);
    }

    public static int? EnteroNulo(this MySqlDataReader r, string columna)
    {
        int i = r.GetOrdinal(columna);
        return r.IsDBNull(i) ? null : r.GetInt32(i);
    }
}
