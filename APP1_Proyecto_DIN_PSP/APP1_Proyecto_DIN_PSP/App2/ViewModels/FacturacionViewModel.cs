using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Windows;
using APP2_Facturacion_PSP.Data;
using APP2_Facturacion_PSP.JsonModels;

namespace APP2_Facturacion_PSP.ViewModels
{
    public class FacturacionViewModel : ViewModelBase
    {
        public ObservableCollection<LineaRespuestaJson> Lineas { get; set; } = new();
        public ObservableCollection<PeticionRegistro> Peticiones { get; set; } = new();

        private PeticionRegistro? _peticionSeleccionada;
        public PeticionRegistro? PeticionSeleccionada
        {
            get => _peticionSeleccionada;
            set
            {
                _peticionSeleccionada = value;
                OnPropertyChanged(nameof(PeticionSeleccionada));
                if (_peticionSeleccionada != null)
                {
                    IdFacturaText = _peticionSeleccionada.idPeticion.ToString();
                    EstadoText = _peticionSeleccionada.estadoFinal;
                }
            }
        }

        private string _idFacturaText = "";
        public string IdFacturaText { get => _idFacturaText; set { _idFacturaText = value; OnPropertyChanged(nameof(IdFacturaText)); } }

        private string _clienteText = "";
        public string ClienteText { get => _clienteText; set { _clienteText = value; OnPropertyChanged(nameof(ClienteText)); } }

        private string _pedidoText = "";
        public string PedidoText { get => _pedidoText; set { _pedidoText = value; OnPropertyChanged(nameof(PedidoText)); } }

        private string _estadoText = "Esperando Pipe...";
        public string EstadoText { get => _estadoText; set { _estadoText = value; OnPropertyChanged(nameof(EstadoText)); } }

        private string _totalText = "";
        public string TotalText { get => _totalText; set { _totalText = value; OnPropertyChanged(nameof(TotalText)); } }

        public string InfoAcercaDe => "Servicio de Facturación PSP | Integrantes: Pareja PSP/DIN | Fecha: 2026 | Versión: 1.0";

        private readonly CancellationTokenSource _cts = new();

        public FacturacionViewModel()
        {
            foreach (var item in JsonPipe.CargarRegistro())
                Peticiones.Add(item);

            _ = JsonPipe.EscucharYResponderAsync(ProcesarEnvio, RegistrarEnUi, _cts.Token);
        }

        private (string JsonRespuesta, PeticionRegistro Registro) ProcesarEnvio(EnvioJson envio)
        {
            string fechaHora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string tipoOp = $"Factura ({envio.detalle.Count} líneas)";

            for (int i = 0; i < envio.detalle.Count; i++)
            {
                if (envio.detalle[i].cantidad <= 0)
                {
                    var error = new ErrorJson
                    {
                        idFactura = envio.idFactura,
                        idCliente = envio.cliente.idCliente,
                        idPedido = envio.pedido.idPedido,
                        estado = "Error de validación",
                        campoError = $"detalle[{i}].cantidad",
                        detalleError = "La cantidad debe ser mayor que 0"
                    };

                    var regError = new PeticionRegistro
                    {
                        idPeticion = envio.idFactura,
                        fechaHora = fechaHora,
                        tipoOperacion = tipoOp,
                        estadoFinal = error.estado,
                        errorTecnico = ""
                    };

                    return (JsonSerializer.Serialize(error), regError);
                }
            }

            var lineasCalculadas = envio.detalle.Select(d => new LineaRespuestaJson
            {
                idPlato = d.idPlato,
                nombre = d.nombre,
                cantidad = d.cantidad,
                precio = d.precio,
                importe = d.precio * d.cantidad
            }).ToList();

            decimal total = lineasCalculadas.Sum(l => l.importe);

            var respuesta = new RespuestaJson
            {
                idFactura = envio.idFactura,
                idCliente = envio.cliente.idCliente,
                idPedido = envio.pedido.idPedido,
                estado = "Procesada correctamente",
                lineas = lineasCalculadas,
                total = total
            };

            var regOk = new PeticionRegistro
            {
                idPeticion = envio.idFactura,
                fechaHora = fechaHora,
                tipoOperacion = tipoOp,
                estadoFinal = respuesta.estado,
                errorTecnico = ""
            };

            return (JsonSerializer.Serialize(respuesta), regOk);
        }

        private void RegistrarEnUi(PeticionRegistro registro)
        {
            Application.Current?.Dispatcher.InvokeAsync(() =>
            {
                Peticiones.Add(registro);
                JsonPipe.GuardarRegistro(Peticiones);
                IdFacturaText = registro.idPeticion.ToString();
                EstadoText = registro.estadoFinal;
            });
        }
    }
}