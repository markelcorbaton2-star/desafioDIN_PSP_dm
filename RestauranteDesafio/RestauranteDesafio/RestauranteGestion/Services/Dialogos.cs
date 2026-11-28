using System.Windows;

namespace RestauranteGestion.Services;

public static class Dialogos
{
    public static void Info(string mensaje) =>
        MessageBox.Show(mensaje, "Restaurante", MessageBoxButton.OK, MessageBoxImage.Information);

    public static void Error(string mensaje) =>
        MessageBox.Show(mensaje, "Error", MessageBoxButton.OK, MessageBoxImage.Error);

    public static bool Confirmar(string mensaje) =>
        MessageBox.Show(mensaje, "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;
}
