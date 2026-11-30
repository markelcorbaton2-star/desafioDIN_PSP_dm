using System.Collections.Generic;

namespace APP2_Facturacion_PSP.JsonModels
{
    public class EnvioJson
    {
        public int idFactura { get; set; }
        public ClienteEnvioJson cliente { get; set; } = new();
        public PedidoEnvioJson pedido { get; set; } = new();
        public List<DetalleEnvioJson> detalle { get; set; } = new();
    }

    public class ClienteEnvioJson
    {
        public int idCliente { get; set; }
        public string nombre { get; set; } = "";
        public string telefono { get; set; } = "";
        public string email { get; set; } = "";
    }

    public class PedidoEnvioJson
    {
        public int idPedido { get; set; }
        public string nombre { get; set; } = "";
        public string fechaPedido { get; set; } = "";
        public EmpleadoEnvioJson empleado { get; set; } = new();
    }

    public class EmpleadoEnvioJson
    {
        public int idEmpleado { get; set; }
        public string nombre { get; set; } = "";
        public string puesto { get; set; } = "";
    }

    public class DetalleEnvioJson
    {
        public int idPlato { get; set; }
        public string nombre { get; set; } = "";
        public decimal precio { get; set; }
        public int cantidad { get; set; }
    }

    public class RespuestaJson
    {
        public int idFactura { get; set; }
        public int idCliente { get; set; }
        public int idPedido { get; set; }
        public string estado { get; set; } = "";
        public List<LineaRespuestaJson> lineas { get; set; } = new();
        public decimal total { get; set; }
    }

    public class LineaRespuestaJson
    {
        public int idPlato { get; set; }
        public string nombre { get; set; } = "";
        public int cantidad { get; set; }
        public decimal precio { get; set; }
        public decimal importe { get; set; }
    }

    public class ErrorJson
    {
        public int idFactura { get; set; }
        public int idCliente { get; set; }
        public int idPedido { get; set; }
        public string estado { get; set; } = "";
        public string campoError { get; set; } = "";
        public string detalleError { get; set; } = "";
    }

    public class PeticionRegistro
    {
        public int idPeticion { get; set; }
        public string fechaHora { get; set; } = "";
        public string tipoOperacion { get; set; } = "";
        public string estadoFinal { get; set; } = "";
        public string errorTecnico { get; set; } = "";
    }
}