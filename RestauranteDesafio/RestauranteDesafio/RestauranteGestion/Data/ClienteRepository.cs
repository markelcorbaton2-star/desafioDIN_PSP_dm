using RestauranteGestion.Models;

namespace RestauranteGestion.Data;

public class ClienteRepository
{
    public List<Cliente> ObtenerTodos()
    {
        var lista = new List<Cliente>();
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "SELECT id_cliente, nombre, telefono, email FROM Clientes ORDER BY nombre");
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(Mapear(r));
        return lista;
    }

    public Cliente? ObtenerPorId(int id)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "SELECT id_cliente, nombre, telefono, email FROM Clientes WHERE id_cliente = @id", null, ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Mapear(r) : null;
    }

    public bool EmailExiste(string email, int excluirId)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "SELECT COUNT(*) FROM Clientes WHERE email = @e AND id_cliente <> @id", null,
            ("@e", email), ("@id", excluirId));
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }

    public int Insertar(Cliente c)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "INSERT INTO Clientes (nombre, telefono, email) VALUES (@n, @t, @e)", null,
            ("@n", c.Nombre), ("@t", c.Telefono), ("@e", string.IsNullOrWhiteSpace(c.Email) ? null : c.Email));
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    public void Actualizar(Cliente c)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "UPDATE Clientes SET nombre = @n, telefono = @t, email = @e WHERE id_cliente = @id", null,
            ("@n", c.Nombre), ("@t", c.Telefono), ("@e", string.IsNullOrWhiteSpace(c.Email) ? null : c.Email), ("@id", c.IdCliente));
        cmd.ExecuteNonQuery();
    }

    public int ContarPedidos(int idCliente)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "SELECT COUNT(*) FROM Pedidos WHERE id_cliente = @id", null, ("@id", idCliente));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>ON DELETE CASCADE: se borran también sus pedidos, detalles y facturas.</summary>
    public void Eliminar(int id)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "DELETE FROM Clientes WHERE id_cliente = @id", null, ("@id", id));
        cmd.ExecuteNonQuery();
    }

    private static Cliente Mapear(MySql.Data.MySqlClient.MySqlDataReader r) => new()
    {
        IdCliente = r.GetInt32("id_cliente"),
        Nombre = r.Texto("nombre"),
        Telefono = r.Texto("telefono"),
        Email = r.Texto("email")
    };
}
