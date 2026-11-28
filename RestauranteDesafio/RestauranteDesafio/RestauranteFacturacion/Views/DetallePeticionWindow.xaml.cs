using System.Windows;
using RestauranteFacturacion.Models;

namespace RestauranteFacturacion.Views;

public partial class DetallePeticionWindow : Window
{
    public DetallePeticionWindow(PeticionRegistro peticion)
    {
        InitializeComponent();
        DataContext = peticion;
    }
}
