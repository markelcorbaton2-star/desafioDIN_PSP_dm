using System.Windows;
using APP2_Facturacion_PSP.ViewModels;

namespace APP2_Facturacion_PSP
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new FacturacionViewModel();
        }
    }
}