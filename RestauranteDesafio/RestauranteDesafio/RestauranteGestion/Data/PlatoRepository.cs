using RestauranteGestion.Models;

namespace RestauranteGestion.Data;

public class PlatoRepository
{
    public List<Plato> ObtenerTodos()
    {
        var lista = new List<Plato>();
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "SELECT id_plato, nombre, precio FROM Platos ORDER BY nombre");
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new Plato { IdPlato = r.GetInt32("id_plato"), Nombre = r.Texto("nombre"), Precio = r.GetDecimal("precio") });
        return lista;
    }

    public bool NombreExiste(string nombre, int excluirId)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "SELECT COUNT(*) FROM Platos WHERE nombre = @n AND id_plato <> @id", null,
            ("@n", nombre), ("@id", excluirId));
        return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
    }

    public int Insertar(Plato p)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "INSERT INTO Platos (nombre, precio) VALUES (@n, @p)", null, ("@n", p.Nombre), ("@p", p.Precio));
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    public void Actualizar(Plato p)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "UPDATE Platos SET nombre = @n, precio = @p WHERE id_plato = @id", null,
            ("@n", p.Nombre), ("@p", p.Precio), ("@id", p.IdPlato));
        cmd.ExecuteNonQuery();
    }

    public int ContarUsosEnPedidos(int idPlato)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "SELECT COUNT(*) FROM DetallePedidos WHERE id_plato = @id", null, ("@id", idPlato));
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>ON DELETE CASCADE en DetallePedidos / PlatoIngredientes; SET NULL en LineasFactura.</summary>
    public void Eliminar(int id)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "DELETE FROM Platos WHERE id_plato = @id", null, ("@id", id));
        cmd.ExecuteNonQuery();
    }
}
