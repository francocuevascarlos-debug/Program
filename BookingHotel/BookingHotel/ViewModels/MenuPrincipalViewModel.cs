using System.Threading.Tasks;
using System.Windows.Input;
using BookingHotel.Services;
using BookingHotel.Views;

namespace BookingHotel.ViewModels
{
    // Menú principal: panel fijo de accesos
    public class MenuPrincipalViewModel : BaseViewModel
    {
        public string Bienvenida => "Hola, " + (Sesion.Actual != null ? Sesion.Actual.NombreUsuario : "");
        public string Rol => Sesion.EsAdmin ? "Administrador" : "Cliente";
        public bool EsAdmin => Sesion.EsAdmin;
        public string TextoReservas => Sesion.EsAdmin ? "Reservas" : "Mis reservas";

        public ICommand MantenimientoCommand { get; }
        public ICommand ReservarCommand { get; }
        public ICommand ReservasCommand { get; }
        public ICommand ReportesCommand { get; }
        public ICommand BackupCommand { get; }
        public ICommand CerrarSesionCommand { get; }

        public MenuPrincipalViewModel()
        {
            Titulo = "Menú principal";
            MantenimientoCommand = new AsyncCommand(() => Navegacion.AbrirAsync(new MantenimientoPage()));
            ReservarCommand = new AsyncCommand(() => Navegacion.AbrirAsync(new CatalogoHotelesPage()));
            ReservasCommand = new AsyncCommand(() => Navegacion.AbrirAsync(new ReservasPage()));
            ReportesCommand = new AsyncCommand(() => Navegacion.AbrirAsync(new ReportesPage()));
            BackupCommand = new AsyncCommand(() => Navegacion.AbrirAsync(new BackupPage()));
            CerrarSesionCommand = new AsyncCommand(() => CerrarSesionAsync());
        }

        async Task CerrarSesionAsync()
        {
            if (!await Dialogos.ConfirmarAsync("Cerrar sesión", "¿Desea salir de su cuenta?")) return;
            Sesion.Cerrar();
            Navegacion.CambiarRaiz(new LoginRegisterPage());
        }
    }
}
