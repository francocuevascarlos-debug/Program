using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Services;
using BookingHotel.Views;

namespace BookingHotel.ViewModels
{
    // Pantalla de bienvenida: el botón se habilita al terminar las animaciones de entrada
    public class StartViewModel : BaseViewModel
    {
        const int MsAnimaciones = 2300;   // un poco más que la animación más larga de la vista

        bool puedeAvanzar;

        public string Marca => "Booking Hotel";
        public string Lema => "Reserva tu estadía ideal";

        public bool PuedeAvanzar
        {
            get => puedeAvanzar;
            set
            {
                if (SetProperty(ref puedeAvanzar, value))
                    ((AsyncCommand)ContinuarCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand ContinuarCommand { get; }

        public StartViewModel()
        {
            Titulo = "Bienvenido";
            ContinuarCommand = new AsyncCommand(() => ContinuarAsync(), () => PuedeAvanzar);
            _ = HabilitarAsync();
        }

        async Task HabilitarAsync()
        {
            await Task.Delay(MsAnimaciones);
            PuedeAvanzar = true;
        }

        Task ContinuarAsync()
        {
            Navegacion.CambiarRaiz(new LoginRegisterPage());
            return Task.CompletedTask;
        }
    }
}
