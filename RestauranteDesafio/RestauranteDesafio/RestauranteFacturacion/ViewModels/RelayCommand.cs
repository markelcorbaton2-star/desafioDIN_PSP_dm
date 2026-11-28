using System.Windows.Input;

namespace RestauranteFacturacion.ViewModels;

public class RelayCommand : ICommand
{
    private readonly Action<object?> _ejecutar;
    private readonly Func<object?, bool>? _puedeEjecutar;

    public RelayCommand(Action<object?> ejecutar, Func<object?, bool>? puedeEjecutar = null)
    {
        _ejecutar = ejecutar;
        _puedeEjecutar = puedeEjecutar;
    }

    public RelayCommand(Action ejecutar, Func<bool>? puedeEjecutar = null)
        : this(_ => ejecutar(), puedeEjecutar == null ? null : _ => puedeEjecutar()) { }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => _puedeEjecutar?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) => _ejecutar(parameter);
}

/// <summary>Comando asíncrono: no bloquea la interfaz y evita doble clic mientras se ejecuta.</summary>
public class AsyncRelayCommand : ICommand
{
    private readonly Func<Task> _ejecutar;
    private readonly Func<bool>? _puedeEjecutar;
    private bool _enEjecucion;

    public AsyncRelayCommand(Func<Task> ejecutar, Func<bool>? puedeEjecutar = null)
    {
        _ejecutar = ejecutar;
        _puedeEjecutar = puedeEjecutar;
    }

    public event EventHandler? CanExecuteChanged
    {
        add => CommandManager.RequerySuggested += value;
        remove => CommandManager.RequerySuggested -= value;
    }

    public bool CanExecute(object? parameter) => !_enEjecucion && (_puedeEjecutar?.Invoke() ?? true);

    public async void Execute(object? parameter)
    {
        _enEjecucion = true;
        CommandManager.InvalidateRequerySuggested();
        try { await _ejecutar(); }
        finally
        {
            _enEjecucion = false;
            CommandManager.InvalidateRequerySuggested();
        }
    }
}
