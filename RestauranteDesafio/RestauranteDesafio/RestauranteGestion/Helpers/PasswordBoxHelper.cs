using System.Windows;
using System.Windows.Controls;

namespace RestauranteGestion.Helpers;

/// <summary>
/// PasswordBox.Password no es una propiedad de dependencia, así que no se puede enlazar
/// directamente. Esta propiedad adjunta permite usar Data Binding (MVVM) con el PasswordBox.
/// </summary>
public static class PasswordBoxHelper
{
    public static readonly DependencyProperty BoundPasswordProperty =
        DependencyProperty.RegisterAttached("BoundPassword", typeof(string), typeof(PasswordBoxHelper),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnBoundPasswordChanged));

    private static readonly DependencyProperty ActualizandoProperty =
        DependencyProperty.RegisterAttached("Actualizando", typeof(bool), typeof(PasswordBoxHelper), new PropertyMetadata(false));

    public static string GetBoundPassword(DependencyObject d) => (string)d.GetValue(BoundPasswordProperty);
    public static void SetBoundPassword(DependencyObject d, string value) => d.SetValue(BoundPasswordProperty, value);

    private static void OnBoundPasswordChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not PasswordBox pb) return;

        pb.PasswordChanged -= AlCambiarPassword;
        if (!(bool)pb.GetValue(ActualizandoProperty))
            pb.Password = e.NewValue as string ?? "";
        pb.PasswordChanged += AlCambiarPassword;
    }

    private static void AlCambiarPassword(object sender, RoutedEventArgs e)
    {
        var pb = (PasswordBox)sender;
        pb.SetValue(ActualizandoProperty, true);
        SetBoundPassword(pb, pb.Password);
        pb.SetValue(ActualizandoProperty, false);
    }
}
