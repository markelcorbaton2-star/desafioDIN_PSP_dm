using APP1_Proyecto_DIN_PSP.Data;
using APP1_Proyecto_DIN_PSP.JsonModels;
using APP1_Proyecto_DIN_PSP.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace APP1_Proyecto_DIN_PSP.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly GenericRepository<Plato> _platosRepo;
        private readonly GenericRepository<Ingrediente> _ingredientesRepo;
        private readonly GenericRepository<Empleado> _empleadosRepo;
        private readonly GenericRepository<Cliente> _clientesRepo;
        private readonly GenericRepository<Pedido> _pedidosRepo;
        private readonly GenericRepository<Factura> _facturasRepo;

        public ObservableCollection<Plato> Platos { get; set; }
        public ObservableCollection<Ingrediente> Ingredientes { get; set; }
        public ObservableCollection<Empleado> Empleados { get; set; }
        public ObservableCollection<Cliente> Clientes { get; set; }
        public ObservableCollection<Pedido> Pedidos { get; set; }
        public ObservableCollection<Factura> Facturas { get; set; }

        private bool _editandoPlato;
        private Plato _platoSeleccionado;
        public Plato PlatoSeleccionado
        {
            get => _platoSeleccionado;
            set
            {
                _platoSeleccionado = value;
                OnPropertyChanged(nameof(PlatoSeleccionado));
                if (_platoSeleccionado != null)
                {
                    PlatoNombre = _platoSeleccionado.Nombre;
                    PlatoPrecio = _platoSeleccionado.Precio.ToString();
                    _editandoPlato = true;
                }
            }
        }

        private string _platoNombre = "";
        public string PlatoNombre { get => _platoNombre; set { _platoNombre = value; OnPropertyChanged(nameof(PlatoNombre)); } }
        private string _platoPrecio = "";
        public string PlatoPrecio { get => _platoPrecio; set { _platoPrecio = value; OnPropertyChanged(nameof(PlatoPrecio)); } }

        private bool _editandoIngrediente;
        private Ingrediente _ingredienteSeleccionado;
        public Ingrediente IngredienteSeleccionado
        {
            get => _ingredienteSeleccionado;
            set
            {
                _ingredienteSeleccionado = value;
                OnPropertyChanged(nameof(IngredienteSeleccionado));
                if (_ingredienteSeleccionado != null)
                {
                    IngredienteNombre = _ingredienteSeleccionado.Nombre;
                    IngredienteStock = _ingredienteSeleccionado.Stock.ToString();
                    IngredienteProveedorId = _ingredienteSeleccionado.IdProveedor.ToString();
                    _editandoIngrediente = true;
                }
            }
        }

        private string _ingredienteNombre = "";
        public string IngredienteNombre { get => _ingredienteNombre; set { _ingredienteNombre = value; OnPropertyChanged(nameof(IngredienteNombre)); } }
        private string _ingredienteStock = "";
        public string IngredienteStock { get => _ingredienteStock; set { _ingredienteStock = value; OnPropertyChanged(nameof(IngredienteStock)); } }
        private string _ingredienteProveedorId = "";
        public string IngredienteProveedorId { get => _ingredienteProveedorId; set { _ingredienteProveedorId = value; OnPropertyChanged(nameof(IngredienteProveedorId)); } }

        private bool _editandoEmpleado;
        private Empleado _empleadoSeleccionado;
        public Empleado EmpleadoSeleccionado
        {
            get => _empleadoSeleccionado;
            set
            {
                _empleadoSeleccionado = value;
                OnPropertyChanged(nameof(EmpleadoSeleccionado));
                if (_empleadoSeleccionado != null)
                {
                    EmpleadoNombre = _empleadoSeleccionado.Nombre;
                    EmpleadoPuesto = _empleadoSeleccionado.Puesto;
                    _editandoEmpleado = true;
                }
            }
        }

        private string _empleadoNombre = "";
        public string EmpleadoNombre { get => _empleadoNombre; set { _empleadoNombre = value; OnPropertyChanged(nameof(EmpleadoNombre)); } }
        private string _empleadoPuesto = "";
        public string EmpleadoPuesto { get => _empleadoPuesto; set { _empleadoPuesto = value; OnPropertyChanged(nameof(EmpleadoPuesto)); } }

        private bool _editandoCliente;
        private Cliente _clienteSeleccionado;
        public Cliente ClienteSeleccionado
        {
            get => _clienteSeleccionado;
            set
            {
                _clienteSeleccionado = value;
                OnPropertyChanged(nameof(ClienteSeleccionado));
                if (_clienteSeleccionado != null)
                {
                    ClienteNombre = _clienteSeleccionado.Nombre;
                    ClienteTelefono = _clienteSeleccionado.Telefono ?? "";
                    ClienteEmail = _clienteSeleccionado.Email ?? "";
                    _editandoCliente = true;
                }
            }
        }

        private string _clienteNombre = "";
        public string ClienteNombre { get => _clienteNombre; set { _clienteNombre = value; OnPropertyChanged(nameof(ClienteNombre)); } }
        private string _clienteTelefono = "";
        public string ClienteTelefono { get => _clienteTelefono; set { _clienteTelefono = value; OnPropertyChanged(nameof(ClienteTelefono)); } }
        private string _clienteEmail = "";
        public string ClienteEmail { get => _clienteEmail; set { _clienteEmail = value; OnPropertyChanged(nameof(ClienteEmail)); } }

        private bool _editandoPedido;
        private Pedido _pedidoSeleccionado;
        public Pedido PedidoSeleccionado
        {
            get => _pedidoSeleccionado;
            set
            {
                _pedidoSeleccionado = value;
                OnPropertyChanged(nameof(PedidoSeleccionado));
                if (_pedidoSeleccionado != null)
                {
                    PedidoNombre = _pedidoSeleccionado.Nombre;
                    PedidoFecha = _pedidoSeleccionado.FechaPedido.ToString("yyyy-MM-dd");
                    PedidoClienteId = _pedidoSeleccionado.IdCliente.ToString();
                    PedidoEmpleadoId = _pedidoSeleccionado.IdEmpleado.ToString();
                    OnPropertyChanged(nameof(PedidoFechaDate));
                    OnPropertyChanged(nameof(PedidoClienteIdInt));
                    OnPropertyChanged(nameof(PedidoEmpleadoIdInt));
                    _editandoPedido = true;
                }
            }
        }

        private string _pedidoNombre = "";
        public string PedidoNombre { get => _pedidoNombre; set { _pedidoNombre = value; OnPropertyChanged(nameof(PedidoNombre)); } }
        private string _pedidoFecha = DateTime.Today.ToString("yyyy-MM-dd");
        public string PedidoFecha { get => _pedidoFecha; set { _pedidoFecha = value; OnPropertyChanged(nameof(PedidoFecha)); OnPropertyChanged(nameof(PedidoFechaDate)); } }
        private string _pedidoClienteId = "";
        public string PedidoClienteId { get => _pedidoClienteId; set { _pedidoClienteId = value; OnPropertyChanged(nameof(PedidoClienteId)); OnPropertyChanged(nameof(PedidoClienteIdInt)); } }
        private string _pedidoEmpleadoId = "";
        public string PedidoEmpleadoId { get => _pedidoEmpleadoId; set { _pedidoEmpleadoId = value; OnPropertyChanged(nameof(PedidoEmpleadoId)); OnPropertyChanged(nameof(PedidoEmpleadoIdInt)); } }

        public DateTime PedidoFechaDate
        {
            get => DateTime.TryParse(PedidoFecha, out var d) ? d : DateTime.Today;
            set { PedidoFecha = value.ToString("yyyy-MM-dd"); OnPropertyChanged(nameof(PedidoFechaDate)); }
        }

        public int PedidoClienteIdInt
        {
            get => int.TryParse(PedidoClienteId, out var id) ? id : 0;
            set { PedidoClienteId = value.ToString(); OnPropertyChanged(nameof(PedidoClienteIdInt)); }
        }

        public int PedidoEmpleadoIdInt
        {
            get => int.TryParse(PedidoEmpleadoId, out var id) ? id : 0;
            set { PedidoEmpleadoId = value.ToString(); OnPropertyChanged(nameof(PedidoEmpleadoIdInt)); }
        }

        private bool _editandoFactura;
        private Factura _facturaSeleccionado;
        public Factura FacturaSeleccionado
        {
            get => _facturaSeleccionado;
            set
            {
                _facturaSeleccionado = value;
                OnPropertyChanged(nameof(FacturaSeleccionado));
                if (_facturaSeleccionado != null)
                {
                    FacturaTotal = _facturaSeleccionado.Total.ToString();
                    FacturaClienteId = _facturaSeleccionado.IdCliente.ToString();
                    _editandoFactura = true;
                }
            }
        }

        private string _facturaTotal = "";
        public string FacturaTotal { get => _facturaTotal; set { _facturaTotal = value; OnPropertyChanged(nameof(FacturaTotal)); } }
        private string _facturaClienteId = "";
        public string FacturaClienteId { get => _facturaClienteId; set { _facturaClienteId = value; OnPropertyChanged(nameof(FacturaClienteId)); } }

        private readonly List<DetalleEnvioJson> _lineasEnvio = new();
        private Plato? _platoParaEnvio;
        public Plato? PlatoParaEnvio { get => _platoParaEnvio; set { _platoParaEnvio = value; OnPropertyChanged(nameof(PlatoParaEnvio)); } }
        private string _cantidadEnvio = "1";
        public string CantidadEnvio { get => _cantidadEnvio; set { _cantidadEnvio = value; OnPropertyChanged(nameof(CantidadEnvio)); } }
        private string _estadoJson = "";
        public string EstadoJson { get => _estadoJson; set { _estadoJson = value; OnPropertyChanged(nameof(EstadoJson)); } }

        private RespuestaJson? _ultimaRespuesta;
        private ErrorJson? _ultimoError;

        public ICommand AnadirPlatoCommand { get; }
        public ICommand ModificarPlatoCommand { get; }
        public ICommand EliminarPlatoCommand { get; }
        public ICommand AnadirIngredienteCommand { get; }
        public ICommand ModificarIngredienteCommand { get; }
        public ICommand EliminarIngredienteCommand { get; }
        public ICommand AnadirEmpleadoCommand { get; }
        public ICommand ModificarEmpleadoCommand { get; }
        public ICommand EliminarEmpleadoCommand { get; }
        public ICommand AnadirClienteCommand { get; }
        public ICommand ModificarClienteCommand { get; }
        public ICommand EliminarClienteCommand { get; }
        public ICommand AnadirPedidoCommand { get; }
        public ICommand ModificarPedidoCommand { get; }
        public ICommand EliminarPedidoCommand { get; }
        public ICommand ModificarFacturaCommand { get; }
        public ICommand EliminarFacturaCommand { get; }
        public ICommand AnadirLineaEnvioCommand { get; }
        public ICommand EnviarJsonCommand { get; }

        public MainViewModel()
        {
            var context = new EscuelaBasicContext();
            _platosRepo = new GenericRepository<Plato>(context);
            _ingredientesRepo = new GenericRepository<Ingrediente>(context);
            _empleadosRepo = new GenericRepository<Empleado>(context);
            _clientesRepo = new GenericRepository<Cliente>(context);
            _pedidosRepo = new GenericRepository<Pedido>(context);
            _facturasRepo = new GenericRepository<Factura>(context);

            CargarDatos();

            AnadirPlatoCommand = new RelayCommand(_ => AnadirPlato());
            ModificarPlatoCommand = new RelayCommand(_ => ModificarPlato());
            EliminarPlatoCommand = new RelayCommand(_ => EliminarPlato());
            AnadirIngredienteCommand = new RelayCommand(_ => AnadirIngrediente());
            ModificarIngredienteCommand = new RelayCommand(_ => ModificarIngrediente());
            EliminarIngredienteCommand = new RelayCommand(_ => EliminarIngrediente());
            AnadirEmpleadoCommand = new RelayCommand(_ => AnadirEmpleado());
            ModificarEmpleadoCommand = new RelayCommand(_ => ModificarEmpleado());
            EliminarEmpleadoCommand = new RelayCommand(_ => EliminarEmpleado());
            AnadirClienteCommand = new RelayCommand(_ => AnadirCliente());
            ModificarClienteCommand = new RelayCommand(_ => ModificarCliente());
            EliminarClienteCommand = new RelayCommand(_ => EliminarCliente());
            AnadirPedidoCommand = new RelayCommand(_ => AnadirPedido());
            ModificarPedidoCommand = new RelayCommand(_ => ModificarPedido());
            EliminarPedidoCommand = new RelayCommand(_ => EliminarPedido());
            ModificarFacturaCommand = new RelayCommand(_ => ModificarFactura());
            EliminarFacturaCommand = new RelayCommand(_ => EliminarFactura());
            AnadirLineaEnvioCommand = new RelayCommand(_ => AnadirLineaEnvio());
            EnviarJsonCommand = new RelayCommand(async _ => await EnviarJsonAsync());
        }

        private static void MostrarError(Exception ex)
        {
            MessageBox.Show(ex.InnerException?.Message ?? ex.Message);
        }

        private void AnadirLineaEnvio()
        {
            if (PlatoParaEnvio == null) return;
            int cant = int.TryParse(CantidadEnvio, out int c) ? c : 1;
            _lineasEnvio.Add(new DetalleEnvioJson
            {
                idPlato = PlatoParaEnvio.IdPlato,
                nombre = PlatoParaEnvio.Nombre,
                precio = PlatoParaEnvio.Precio,
                cantidad = cant
            });
            EstadoJson = $"Líneas: {_lineasEnvio.Count}";
        }

        private async Task EnviarJsonAsync()
        {
            try
            {
                int idFact = FacturaSeleccionado?.IdFactura ?? (Facturas.Count > 0 ? Facturas.Max(f => f.IdFactura) + 1 : 1);
                int idCli = int.TryParse(FacturaClienteId, out int cid) ? cid : (Clientes.FirstOrDefault()?.IdCliente ?? 1);
                var cli = Clientes.FirstOrDefault(c => c.IdCliente == idCli);
                var ped = Pedidos.FirstOrDefault(p => p.IdCliente == idCli) ?? Pedidos.FirstOrDefault();
                var emp = ped != null ? Empleados.FirstOrDefault(e => e.IdEmpleado == ped.IdEmpleado) : Empleados.FirstOrDefault();

                var lineas = _lineasEnvio.Count > 0
                    ? new List<DetalleEnvioJson>(_lineasEnvio)
                    : Platos.Take(2).Select(p => new DetalleEnvioJson
                    {
                        idPlato = p.IdPlato,
                        nombre = p.Nombre,
                        precio = p.Precio,
                        cantidad = 1
                    }).ToList();

                var envio = new EnvioJson
                {
                    idFactura = idFact,
                    cliente = new ClienteEnvioJson
                    {
                        idCliente = cli?.IdCliente ?? idCli,
                        nombre = cli?.Nombre ?? "",
                        telefono = cli?.Telefono ?? "",
                        email = cli?.Email ?? ""
                    },
                    pedido = new PedidoEnvioJson
                    {
                        idPedido = ped?.IdPedido ?? 1,
                        nombre = ped?.Nombre ?? "",
                        fechaPedido = ped?.FechaPedido.ToString("yyyy-MM-dd") ?? DateTime.Today.ToString("yyyy-MM-dd"),
                        empleado = new EmpleadoEnvioJson
                        {
                            idEmpleado = emp?.IdEmpleado ?? 1,
                            nombre = emp?.Nombre ?? "",
                            puesto = emp?.Puesto ?? ""
                        }
                    },
                    detalle = lineas
                };

                var (resp, err) = await JsonPipe.EnviarYRecibirAsync(envio);
                _lineasEnvio.Clear();
                _ultimaRespuesta = resp;
                _ultimoError = err;
                LeerResultadoJson();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void LeerResultadoJson()
        {
            try
            {
                if (_ultimoError != null)
                {
                    EstadoJson = $"{_ultimoError.estado}: {_ultimoError.detalleError}";
                    MessageBox.Show($"{_ultimoError.estado}\nCampo: {_ultimoError.campoError}\n{_ultimoError.detalleError}");
                    return;
                }

                if (_ultimaRespuesta != null)
                {
                    FacturaTotal = _ultimaRespuesta.total.ToString();
                    FacturaClienteId = _ultimaRespuesta.idCliente.ToString();

                    using var ctx = new EscuelaBasicContext();
                    var factDb = _ultimaRespuesta.idFactura > 0
                        ? ctx.Facturas.FirstOrDefault(f => f.IdFactura == _ultimaRespuesta.idFactura)
                        : null;

                    int idClienteValido = ctx.Clientes.Any(c => c.IdCliente == _ultimaRespuesta.idCliente)
                        ? _ultimaRespuesta.idCliente
                        : ctx.Clientes.Select(c => c.IdCliente).FirstOrDefault();

                    if (factDb != null)
                    {
                        factDb.Total = _ultimaRespuesta.total;
                        if (idClienteValido > 0) factDb.IdCliente = idClienteValido;
                        ctx.SaveChanges();
                    }
                    else if (idClienteValido > 0)
                    {
                        int siguienteId = ctx.Facturas.Any() ? ctx.Facturas.Max(f => f.IdFactura) + 1 : 1;
                        ctx.Facturas.Add(new Factura
                        {
                            IdFactura = siguienteId,
                            Total = _ultimaRespuesta.total,
                            IdCliente = idClienteValido
                        });
                        ctx.SaveChanges();
                    }

                    _editandoFactura = false;
                    _facturaSeleccionado = null;
                    OnPropertyChanged(nameof(FacturaSeleccionado));
                    CargarDatos();
                    EstadoJson = $"{_ultimaRespuesta.estado} | Total: {_ultimaRespuesta.total}";
                }
                else
                {
                    EstadoJson = "Sin respuesta aún";
                }
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void CargarDatos()
        {
            Platos = _platosRepo.GetAll();
            OnPropertyChanged(nameof(Platos));

            Ingredientes = _ingredientesRepo.GetAll();
            OnPropertyChanged(nameof(Ingredientes));

            Empleados = _empleadosRepo.GetAll();
            OnPropertyChanged(nameof(Empleados));

            Clientes = _clientesRepo.GetAll();
            OnPropertyChanged(nameof(Clientes));

            Pedidos = _pedidosRepo.GetAll();
            OnPropertyChanged(nameof(Pedidos));

            Facturas = _facturasRepo.GetAll();
            OnPropertyChanged(nameof(Facturas));
        }

        private void AnadirPlato()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(PlatoNombre) || !decimal.TryParse(PlatoPrecio, out decimal precio) || precio <= 0)
                {
                    MessageBox.Show("Datos no válidos.");
                    return;
                }
                int nuevoId = Platos.Count > 0 ? Platos.Max(x => x.IdPlato) + 1 : 1;
                var item = new Plato { IdPlato = nuevoId, Nombre = PlatoNombre, Precio = precio };
                _platosRepo.Add(item);
                _editandoPlato = false;
                _platoSeleccionado = null;
                OnPropertyChanged(nameof(PlatoSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void ModificarPlato()
        {
            try
            {
                if (!_editandoPlato || PlatoSeleccionado == null) return;
                if (string.IsNullOrWhiteSpace(PlatoNombre) || !decimal.TryParse(PlatoPrecio, out decimal precio) || precio <= 0)
                {
                    MessageBox.Show("Datos no válidos.");
                    return;
                }
                PlatoSeleccionado.Nombre = PlatoNombre;
                PlatoSeleccionado.Precio = precio;
                _platosRepo.Update(PlatoSeleccionado);
                _editandoPlato = false;
                _platoSeleccionado = null;
                OnPropertyChanged(nameof(PlatoSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void EliminarPlato()
        {
            try
            {
                if (PlatoSeleccionado == null) return;
                _platosRepo.Delete(PlatoSeleccionado);
                _editandoPlato = false;
                _platoSeleccionado = null;
                OnPropertyChanged(nameof(PlatoSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void AnadirIngrediente()
        {
            try
            {
                int nuevoId = Ingredientes.Count > 0 ? Ingredientes.Max(x => x.IdIngrediente) + 1 : 1;
                var item = new Ingrediente { IdIngrediente = nuevoId, Nombre = IngredienteNombre, Stock = int.Parse(IngredienteStock), IdProveedor = int.Parse(IngredienteProveedorId) };
                _ingredientesRepo.Add(item);
                _editandoIngrediente = false;
                _ingredienteSeleccionado = null;
                OnPropertyChanged(nameof(IngredienteSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void ModificarIngrediente()
        {
            try
            {
                if (!_editandoIngrediente || IngredienteSeleccionado == null) return;
                IngredienteSeleccionado.Nombre = IngredienteNombre;
                IngredienteSeleccionado.Stock = int.Parse(IngredienteStock);
                IngredienteSeleccionado.IdProveedor = int.Parse(IngredienteProveedorId);
                _ingredientesRepo.Update(IngredienteSeleccionado);
                _editandoIngrediente = false;
                _ingredienteSeleccionado = null;
                OnPropertyChanged(nameof(IngredienteSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void EliminarIngrediente()
        {
            try
            {
                if (IngredienteSeleccionado == null) return;
                _ingredientesRepo.Delete(IngredienteSeleccionado);
                _editandoIngrediente = false;
                _ingredienteSeleccionado = null;
                OnPropertyChanged(nameof(IngredienteSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void AnadirEmpleado()
        {
            try
            {
                var item = new Empleado { Nombre = EmpleadoNombre, Puesto = EmpleadoPuesto };
                _empleadosRepo.Add(item);
                _editandoEmpleado = false;
                _empleadoSeleccionado = null;
                OnPropertyChanged(nameof(EmpleadoSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void ModificarEmpleado()
        {
            try
            {
                if (!_editandoEmpleado || EmpleadoSeleccionado == null) return;
                EmpleadoSeleccionado.Nombre = EmpleadoNombre;
                EmpleadoSeleccionado.Puesto = EmpleadoPuesto;
                _empleadosRepo.Update(EmpleadoSeleccionado);
                _editandoEmpleado = false;
                _empleadoSeleccionado = null;
                OnPropertyChanged(nameof(EmpleadoSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void EliminarEmpleado()
        {
            try
            {
                if (EmpleadoSeleccionado == null) return;
                _empleadosRepo.Delete(EmpleadoSeleccionado);
                _editandoEmpleado = false;
                _empleadoSeleccionado = null;
                OnPropertyChanged(nameof(EmpleadoSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void AnadirCliente()
        {
            try
            {
                int nuevoId = Clientes.Count > 0 ? Clientes.Max(x => x.IdCliente) + 1 : 1;
                var item = new Cliente { IdCliente = nuevoId, Nombre = ClienteNombre, Telefono = ClienteTelefono, Email = ClienteEmail };
                _clientesRepo.Add(item);
                _editandoCliente = false;
                _clienteSeleccionado = null;
                OnPropertyChanged(nameof(ClienteSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void ModificarCliente()
        {
            try
            {
                if (!_editandoCliente || ClienteSeleccionado == null) return;
                ClienteSeleccionado.Nombre = ClienteNombre;
                ClienteSeleccionado.Telefono = ClienteTelefono;
                ClienteSeleccionado.Email = ClienteEmail;
                _clientesRepo.Update(ClienteSeleccionado);
                _editandoCliente = false;
                _clienteSeleccionado = null;
                OnPropertyChanged(nameof(ClienteSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void EliminarCliente()
        {
            try
            {
                if (ClienteSeleccionado == null) return;
                _clientesRepo.Delete(ClienteSeleccionado);
                _editandoCliente = false;
                _clienteSeleccionado = null;
                OnPropertyChanged(nameof(ClienteSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void AnadirPedido()
        {
            try
            {
                var item = new Pedido { Nombre = PedidoNombre, FechaPedido = DateOnly.Parse(PedidoFecha), IdCliente = int.Parse(PedidoClienteId), IdEmpleado = int.Parse(PedidoEmpleadoId) };
                _pedidosRepo.Add(item);
                _editandoPedido = false;
                _pedidoSeleccionado = null;
                OnPropertyChanged(nameof(PedidoSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void ModificarPedido()
        {
            try
            {
                if (!_editandoPedido || PedidoSeleccionado == null) return;
                PedidoSeleccionado.Nombre = PedidoNombre;
                PedidoSeleccionado.FechaPedido = DateOnly.Parse(PedidoFecha);
                PedidoSeleccionado.IdCliente = int.Parse(PedidoClienteId);
                PedidoSeleccionado.IdEmpleado = int.Parse(PedidoEmpleadoId);
                _pedidosRepo.Update(PedidoSeleccionado);
                _editandoPedido = false;
                _pedidoSeleccionado = null;
                OnPropertyChanged(nameof(PedidoSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void EliminarPedido()
        {
            try
            {
                if (PedidoSeleccionado == null) return;
                _pedidosRepo.Delete(PedidoSeleccionado);
                _editandoPedido = false;
                _pedidoSeleccionado = null;
                OnPropertyChanged(nameof(PedidoSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void ModificarFactura()
        {
            try
            {
                if (!_editandoFactura || FacturaSeleccionado == null) return;
                FacturaSeleccionado.Total = decimal.Parse(FacturaTotal);
                FacturaSeleccionado.IdCliente = int.Parse(FacturaClienteId);
                _facturasRepo.Update(FacturaSeleccionado);
                _editandoFactura = false;
                _facturaSeleccionado = null;
                OnPropertyChanged(nameof(FacturaSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }

        private void EliminarFactura()
        {
            try
            {
                if (FacturaSeleccionado == null) return;
                _facturasRepo.Delete(FacturaSeleccionado);
                _editandoFactura = false;
                _facturaSeleccionado = null;
                OnPropertyChanged(nameof(FacturaSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MostrarError(ex); }
        }
    }
}