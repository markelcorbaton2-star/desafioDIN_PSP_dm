namespace RestauranteGestion.Models;

public class Pedido
{
    public int IdPedido { get; set; }
    public string Nombre { get; set; } = "";
    public DateTime FechaPedido { get; set; }
    public int IdCliente { get; set; }
    public int? IdEmpleado { get; set; }
    public string ClienteNombre { get; set; } = "";
    public string EmpleadoNombre { get; set; } = "";
    public decimal Total { get; set; }

    public string Etiqueta => $"#{IdPedido} · {Nombre} · {ClienteNombre}";
}

/// <summary>Línea de un pedido (tabla intermedia N:M Pedidos-Platos con el atributo "cantidad").</summary>
public class DetallePedido
{
    public int IdPedido { get; set; }
    public int IdPlato { get; set; }
    public string PlatoNombre { get; set; } = "";
    public decimal Precio { get; set; }
    public int Cantidad { get; set; }
    public decimal Subtotal => Precio * Cantidad;
}
