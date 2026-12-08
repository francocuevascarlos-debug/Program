using System;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BookingHotel.ViewModels
{
    // ICommand asíncrono: se desactiva mientras se ejecuta, para evitar dobles toques
    public class AsyncCommand : ICommand
    {
        readonly Func<object, Task> ejecutar;
        readonly Func<object, bool> puedeEjecutar;
        bool ejecutando;

        public AsyncCommand(Func<Task> ejecutar, Func<bool> puedeEjecutar = null)
        {
            this.ejecutar = _ => ejecutar();
            if (puedeEjecutar != null) this.puedeEjecutar = _ => puedeEjecutar();
        }

        public AsyncCommand(Func<object, Task> ejecutar, Func<object, bool> puedeEjecutar = null)
        {
            this.ejecutar = ejecutar;
            this.puedeEjecutar = puedeEjecutar;
        }

        public event EventHandler CanExecuteChanged;

        public bool CanExecute(object parametro) =>
            !ejecutando && (puedeEjecutar == null || puedeEjecutar(parametro));

        public async void Execute(object parametro)
        {
            if (!CanExecute(parametro)) return;
            ejecutando = true;
            RaiseCanExecuteChanged();
            try { await ejecutar(parametro); }
            finally { ejecutando = false; RaiseCanExecuteChanged(); }
        }

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
