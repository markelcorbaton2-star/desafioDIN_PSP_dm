# Desafío PSP + DIN · Restaurante

Dos aplicaciones WPF (C#, .NET 10) que se comunican por **Named Pipes** con mensajes **JSON**.

| App | Proyecto | Qué hace |
|---|---|---|
| App 1 | `RestauranteGestion` | Login + CRUD (Clientes, Platos, Pedidos con líneas, Facturas) sobre MySQL. Envía la factura a la App 2 y guarda lo que devuelve. |
| App 2 | `RestauranteFacturacion` | Servidor de la tubería. Valida, calcula (subtotal, descuento, IVA, total), responde y registra cada petición en `registro_peticiones.json`. Sin base de datos. |

## Cómo ejecutarlo
1. Enciende **MySQL en XAMPP** y ejecuta `SQL/Base_de_Datos.sql` en phpMyAdmin (borra y recrea la BD `RESTAURANTE`).
2. Si tu MySQL tiene contraseña, cámbiala en `RestauranteGestion/Config/Configuracion.cs`.
3. Abre `RestauranteDesafio.slnx` en Visual Studio 2022/2026 (carga de trabajo «Desarrollo de escritorio con .NET»). El paquete `MySql.Data` se restaura solo.
4. Arranca **primero la App 2** (`RestauranteFacturacion`) y luego la App 1. Para tener las dos a la vez: clic derecho en la solución → *Configurar proyectos de inicio* → *Varios proyectos* → ambos en «Iniciar».
5. Login de la App 1: **admin / admin1234**.

## Probar el flujo
- Pestaña **Facturación** → selecciona la factura 1 → **Enviar a App 2**. La App 2 muestra la petición y la App 1 guarda total y líneas en la BD.
- Marca **«Simular dato erróneo»** y vuelve a enviar → la App 2 responde con el JSON de error (`detalle[0].cantidad`).
- El pedido 4 no tiene factura: «Generar» y envíala (supera 50 € → descuento del 10 %).
- Cierra y abre la App 2: el historial se carga desde `registro_peticiones.json` (carpeta `bin/.../net10.0-windows/`).

## Dónde está cada requisito del PDF
- **MVVM + INotifyPropertyChanged + Data Binding (TwoWay, SelectedItem):** `ViewModels/` y `Views/` de la App 1.
- **Validación al crear/modificar, ON UPDATE / ON DELETE:** `ClientesViewModel`, `PlatosViewModel`, `PedidosViewModel` y `SQL/Base_de_Datos.sql`.
- **Controles obligatorios:** TextBox, DatePicker, ComboBox, CheckBox, Button, ListBox, PasswordBox, DataGrid, Grid, StackPanel, DockPanel, GroupBox/Border, Label, Image, Menu.
- **Named Pipes:** `Services/ClienteTuberia.cs` (App 1) y `Services/ServidorTuberia.cs` (App 2).
- **Hilos + Dispatcher:** `ServidorTuberia` (`Task.Run`) y `MainViewModel.AlProcesarPeticion` (`Dispatcher.InvokeAsync`) en la App 2.
- **Registro en JSON al abrir/cerrar:** `Services/RegistroJsonStore.cs`.
- **Acerca de / Autores:** `Views/AcercaDeWindow.xaml` en ambas apps.
