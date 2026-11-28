using APP1_Proyecto_DIN_PSP.Data;
using APP1_Proyecto_DIN_PSP.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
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
                    _editandoPedido = true;
                }
            }
        }

        private string _pedidoNombre = "";
        public string PedidoNombre { get => _pedidoNombre; set { _pedidoNombre = value; OnPropertyChanged(nameof(PedidoNombre)); } }
        private string _pedidoFecha = "yyyy-MM-dd";
        public string PedidoFecha { get => _pedidoFecha; set { _pedidoFecha = value; OnPropertyChanged(nameof(PedidoFecha)); } }
        private string _pedidoClienteId = "";
        public string PedidoClienteId { get => _pedidoClienteId; set { _pedidoClienteId = value; OnPropertyChanged(nameof(PedidoClienteId)); } }
        private string _pedidoEmpleadoId = "";
        public string PedidoEmpleadoId { get => _pedidoEmpleadoId; set { _pedidoEmpleadoId = value; OnPropertyChanged(nameof(PedidoEmpleadoId)); } }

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
        public ICommand AnadirFacturaCommand { get; }
        public ICommand ModificarFacturaCommand { get; }
        public ICommand EliminarFacturaCommand { get; }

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
            AnadirFacturaCommand = new RelayCommand(_ => AnadirFactura());
            ModificarFacturaCommand = new RelayCommand(_ => ModificarFactura());
            EliminarFacturaCommand = new RelayCommand(_ => EliminarFactura());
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
                var item = new Plato { Nombre = PlatoNombre, Precio = decimal.Parse(PlatoPrecio) };
                _platosRepo.Add(item);
                _editandoPlato = false;
                _platoSeleccionado = null;
                OnPropertyChanged(nameof(PlatoSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void ModificarPlato()
        {
            try
            {
                if (!_editandoPlato || PlatoSeleccionado == null) return;
                PlatoSeleccionado.Nombre = PlatoNombre;
                PlatoSeleccionado.Precio = decimal.Parse(PlatoPrecio);
                _platosRepo.Update(PlatoSeleccionado);
                _editandoPlato = false;
                _platoSeleccionado = null;
                OnPropertyChanged(nameof(PlatoSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void AnadirIngrediente()
        {
            try
            {
                var item = new Ingrediente { Nombre = IngredienteNombre, Stock = int.Parse(IngredienteStock), IdProveedor = int.Parse(IngredienteProveedorId) };
                _ingredientesRepo.Add(item);
                _editandoIngrediente = false;
                _ingredienteSeleccionado = null;
                OnPropertyChanged(nameof(IngredienteSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void AnadirCliente()
        {
            try
            {
                var item = new Cliente { Nombre = ClienteNombre, Telefono = ClienteTelefono, Email = ClienteEmail };
                _clientesRepo.Add(item);
                _editandoCliente = false;
                _clienteSeleccionado = null;
                OnPropertyChanged(nameof(ClienteSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void AnadirFactura()
        {
            try
            {
                var item = new Factura { Total = decimal.Parse(FacturaTotal), IdCliente = int.Parse(FacturaClienteId) };
                _facturasRepo.Add(item);
                _editandoFactura = false;
                _facturaSeleccionado = null;
                OnPropertyChanged(nameof(FacturaSeleccionado));
                CargarDatos();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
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
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}