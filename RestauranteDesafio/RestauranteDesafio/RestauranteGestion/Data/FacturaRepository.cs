using MySql.Data.MySqlClient;
using RestauranteGestion.Models;

namespace RestauranteGestion.Data;

public class FacturaRepository
{
    public List<Factura> ObtenerTodas()
    {
        var lista = new List<Factura>();
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, @"
            SELECT f.id_factura, f.id_pedido, f.id_cliente, p.nombre AS pedido, c.nombre AS cliente,
                   f.subtotal, f.descuento, f.iva, f.total, f.estado, f.mensaje_error, f.fecha_proceso
              FROM FACTURAS f
              JOIN Pedidos p ON p.id_pedido = f.id_pedido
              JOIN Clientes c ON c.id_cliente = f.id_cliente
             ORDER BY f.id_factura");
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            int iFecha = r.GetOrdinal("fecha_proceso");
            lista.Add(new Factura
            {
                IdFactura = r.GetInt32("id_factura"),
                IdPedido = r.GetInt32("id_pedido"),
                IdCliente = r.GetInt32("id_cliente"),
                PedidoNombre = r.Texto("pedido"),
                ClienteNombre = r.Texto("cliente"),
                Subtotal = r.GetDecimal("subtotal"),
                Descuento = r.GetDecimal("descuento"),
                Iva = r.GetDecimal("iva"),
                Total = r.GetDecimal("total"),
                Estado = r.Texto("estado"),
                MensajeError = r.Texto("mensaje_error"),
                FechaProceso = r.IsDBNull(iFecha) ? null : r.GetDateTime(iFecha)
            });
        }
        return lista;
    }

    public List<LineaFactura> ObtenerLineas(int idFactura)
    {
        var lista = new List<LineaFactura>();
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con,
            "SELECT id_linea, id_factura, id_plato, nombre_plato, cantidad, precio, importe FROM LineasFactura WHERE id_factura = @id ORDER BY id_linea",
            null, ("@id", idFactura));
        using var r = cmd.ExecuteReader();
        while (r.Read())
            lista.Add(new LineaFactura
            {
                IdLinea = r.GetInt32("id_linea"),
                IdFactura = r.GetInt32("id_factura"),
                IdPlato = r.EnteroNulo("id_plato"),
                NombrePlato = r.Texto("nombre_plato"),
                Cantidad = r.GetInt32("cantidad"),
                Precio = r.GetDecimal("precio"),
                Importe = r.GetDecimal("importe")
            });
        return lista;
    }

    /// <summary>Crea una factura pendiente a partir de un pedido (el cliente se toma del pedido).</summary>
    public int Crear(int idPedido)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con,
            "INSERT INTO FACTURAS (id_pedido, id_cliente) SELECT id_pedido, id_cliente FROM Pedidos WHERE id_pedido = @p", null,
            ("@p", idPedido));
        cmd.ExecuteNonQuery();
        return (int)cmd.LastInsertedId;
    }

    /// <summary>Guarda en la BD lo que ha devuelto la App 2 (transacción: o se guarda todo o nada).</summary>
    public void GuardarProcesada(RespuestaFacturaDto resp)
    {
        using var con = Db.Abrir();
        using var tx = con.BeginTransaction();
        try
        {
            using (var upd = Db.Comando(con, @"
                UPDATE FACTURAS
                   SET subtotal = @s, descuento = @d, iva = @i, total = @t,
                       estado = @e, mensaje_error = NULL, fecha_proceso = NOW()
                 WHERE id_factura = @id", tx,
                ("@s", resp.Subtotal), ("@d", resp.Descuento), ("@i", resp.Iva), ("@t", resp.Total),
                ("@e", resp.Estado), ("@id", resp.IdFactura)))
                upd.ExecuteNonQuery();

            using (var del = Db.Comando(con, "DELETE FROM LineasFactura WHERE id_factura = @id", tx, ("@id", resp.IdFactura)))
                del.ExecuteNonQuery();

            foreach (var l in resp.Lineas)
            {
                using var ins = Db.Comando(con, @"
                    INSERT INTO LineasFactura (id_factura, id_plato, nombre_plato, cantidad, precio, importe)
                    VALUES (@f, @p, @n, @c, @pr, @im)", tx,
                    ("@f", resp.IdFactura), ("@p", l.IdPlato), ("@n", l.Nombre),
                    ("@c", l.Cantidad), ("@pr", l.Precio), ("@im", l.Importe));
                ins.ExecuteNonQuery();
            }
            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public void GuardarError(int idFactura, ErrorFacturaDto error)
    {
        using var con = Db.Abrir();
        string mensaje = $"{error.CampoError}: {error.DetalleError}";
        if (mensaje.Length > 250) mensaje = mensaje[..250];
        using var cmd = Db.Comando(con,
            "UPDATE FACTURAS SET estado = @e, mensaje_error = @m, fecha_proceso = NOW() WHERE id_factura = @id", null,
            ("@e", error.Estado), ("@m", mensaje), ("@id", idFactura));
        cmd.ExecuteNonQuery();
    }

    /// <summary>ON DELETE CASCADE: se borran también sus líneas.</summary>
    public void Eliminar(int idFactura)
    {
        using var con = Db.Abrir();
        using var cmd = Db.Comando(con, "DELETE FROM FACTURAS WHERE id_factura = @id", null, ("@id", idFactura));
        cmd.ExecuteNonQuery();
    }
}
