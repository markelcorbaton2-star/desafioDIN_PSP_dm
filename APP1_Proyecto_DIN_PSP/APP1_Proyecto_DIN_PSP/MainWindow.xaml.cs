using System.Windows;
using APP1_Proyecto_DIN_PSP.ViewModels;

namespace APP1_Proyecto_DIN_PSP
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainViewModel();
        }
    }
}