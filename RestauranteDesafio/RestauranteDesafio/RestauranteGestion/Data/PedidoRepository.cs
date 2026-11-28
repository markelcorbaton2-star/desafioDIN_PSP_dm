using MySql.Data.MySqlClient;
using RestauranteGestion.Models;

namespace RestauranteGestion.Data;

public class PedidoRepository
{
    private const string SelectPedidos = @"
        SELECT p.id_pedido, p.nombre, p.fecha_pedido, p.id_cliente, p.id_empleado,
               c.nombre AS cliente,
               (SELECT e.nombre FROM Empleados e WHERE e.id_empleado = p.id_empleado) AS empleado,
               (SELECT COALESCE(SUM(dp.cantidad * pl.precio), 0)
                  FROM DetallePedidos dp JOIN Platos pl ON pl.id_plato = dp.id_plato
                 WHERE dp.id_pedido = p.id_pedido) AS total
          FROM Pedidos p
          JOIN Clientes c ON c.id_cliente = p.id_cliente";

    public List<Pedido> ObtenerTodos()
    {
        var lista = new List<Pedido>();
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, SelectPedidos + " ORDER BY p.id_pedido");
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(Mapear(r));
        return lista;
    }

    public Pedido? ObtenerPorId(int id)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, SelectPedidos + " WHERE p.id_pedido = @id", null, ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read() ? Mapear(r) : null;
    }

    public List<Pedido> ObtenerSinFactura()
    {
        var lista = new List<Pedido>();
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, SelectPedidos + " WHERE p.id_pedido NOT IN (SELECT id_pedido FROM FACTURAS) ORDER BY p.id_pedido");
        using var r = cmd.ExecuteReader();
        while (r.Read()) lista.Add(Mapear(r));
        return lista;
    }

    public List<Empleado> ObtenerEmpleados()
    {
        var lista = new List<Empleado>();
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "SELECT id_empleado, nombre, puesto FROM Empleados ORDER BY nombre");
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new Empleado { IdEmpleado = r.GetInt32("id_empleado"), Nombre = r.Texto("nombre"), Puesto = r.Texto("puesto") });
        return lista;
    }

    public Empleado? ObtenerEmpleado(int id)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "SELECT id_empleado, nombre, puesto FROM Empleados WHERE id_empleado = @id", null, ("@id", id));
        using var r = cmd.ExecuteReader();
        return r.Read()
            ? new Empleado { IdEmpleado = r.GetInt32("id_empleado"), Nombre = r.Texto("nombre"), Puesto = r.Texto("puesto") }
            : null;
    }

    public int Insertar(Pedido p)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con,
            "INSERT INTO Pedidos (nombre, fecha_pedido, id_cliente, id_empleado) VALUES (@n, @f, @c, @e)", null,
            ("@n", p.Nombre), ("@f", p.FechaPedido.Date), ("@c", p.IdCliente), ("@e", p.IdEmpleado));
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    public void Actualizar(Pedido p)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con,
            "UPDATE Pedidos SET nombre = @n, fecha_pedido = @f, id_cliente = @c, id_empleado = @e WHERE id_pedido = @id", null,
            ("@n", p.Nombre), ("@f", p.FechaPedido.Date), ("@c", p.IdCliente), ("@e", p.IdEmpleado), ("@id", p.IdPedido));
        cmd.ExecuteNonQuery();
    }

    /// <summary>ON DELETE CASCADE: se borran sus líneas (DetallePedidos) y su factura.</summary>
    public void Eliminar(int id)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "DELETE FROM Pedidos WHERE id_pedido = @id", null, ("@id", id));
        cmd.ExecuteNonQuery();
    }

    // ===== Líneas del pedido (tabla intermedia N:M) =====
    public List<DetallePedido> ObtenerDetalle(int idPedido)
    {
        var lista = new List<DetallePedido>();
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, @"
            SELECT dp.id_pedido, dp.id_plato, pl.nombre, pl.precio, dp.cantidad
              FROM DetallePedidos dp
              JOIN Platos pl ON pl.id_plato = dp.id_plato
             WHERE dp.id_pedido = @id
             ORDER BY dp.id_plato", null, ("@id", idPedido));
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new DetallePedido
            {
                IdPedido = r.GetInt32("id_pedido"),
                IdPlato = r.GetInt32("id_plato"),
                PlatoNombre = r.Texto("nombre"),
                Precio = r.GetDecimal("precio"),
                Cantidad = r.GetInt32("cantidad")
            });
        return lista;
    }

    /// <summary>Añade la línea o, si el plato ya estaba en el pedido, actualiza su cantidad.</summary>
    public void GuardarLinea(int idPedido, int idPlato, int cantidad)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, @"
            INSERT INTO DetallePedidos (id_pedido, id_plato, cantidad) VALUES (@p, @pl, @c)
            ON DUPLICATE KEY UPDATE cantidad = @c", null,
            ("@p", idPedido), ("@pl", idPlato), ("@c", cantidad));
        cmd.ExecuteNonQuery();
    }

    public void EliminarLinea(int idPedido, int idPlato)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "DELETE FROM DetallePedidos WHERE id_pedido = @p AND id_plato = @pl", null,
            ("@p", idPedido), ("@pl", idPlato));
        cmd.ExecuteNonQuery();
    }

    private static Pedido Mapear(MySqlDataReader r) => new()
    {
        IdPedido = r.GetInt32("id_pedido"),
        Nombre = r.Texto("nombre"),
        FechaPedido = r.GetDateTime("fecha_pedido"),
        IdCliente = r.GetInt32("id_cliente"),
        IdEmpleado = r.EnteroNulo("id_empleado"),
        ClienteNombre = r.Texto("cliente"),
        EmpleadoNombre = r.Texto("empleado") is { Length: > 0 } e ? e : "(sin empleado)",
        Total = r.GetDecimal("total")
    };
}
