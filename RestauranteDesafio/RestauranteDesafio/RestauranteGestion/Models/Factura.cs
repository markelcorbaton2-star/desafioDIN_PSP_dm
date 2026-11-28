namespace RestauranteGestion.Models;

public class Factura
{
    public int IdFactura { get; set; }
    public int IdPedido { get; set; }
    public int IdCliente { get; set; }
    public string PedidoNombre { get; set; } = "";
    public string ClienteNombre { get; set; } = "";
    public decimal Subtotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal Iva { get; set; }
    public decimal Total { get; set; }
    public string Estado { get; set; } = "Pendiente";
    public string MensajeError { get; set; } = "";
    public DateTime? FechaProceso { get; set; }
}

public class LineaFactura
{
    public int IdLinea { get; set; }
    public int IdFactura { get; set; }
    public int? IdPlato { get; set; }
    public string NombrePlato { get; set; } = "";
    public int Cantidad { get; set; }
    public decimal Precio { get; set; }
    public decimal Importe { get; set; }
}
